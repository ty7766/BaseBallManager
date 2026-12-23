using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 누끼를 딴 선수 사진을 카드에 놓아 보면서 마우스로 옮기고 키워 저장하는 창.
/// 누끼는 PhotoPipeline 이 따고 여기서는 자리만 정한다. 저장하면 그 자리로 자른 사진이 게임에 들어간다
/// </summary>
public class PhotoAdjustWindow : EditorWindow
{
    private const string AllTeams = "전체 팀";
    private const string SavingMessage = "저장하는 중입니다 (4초쯤). 다른 선수를 골라도 됩니다";
    private const float ListWidth = 210f;
    private const float RowHeight = 22f;
    private const float ToolbarHeight = 118f;
    //휠 한 칸(delta 3)에 약 3% 커진다
    private const float WheelZoomBase = 1.01f;
    //카드 592장에서 잰 보통 머리 끝 · 눈 높이 (사진 틀 비율). 이 두 줄에 맞추면 다른 카드와 크기가 비슷하다
    private const float UsualHeadTop = 0.094f;
    private const float UsualEyeLine = 0.21f;
    private static readonly Vector2 SliderPivot = new Vector2(0.5f, UsualEyeLine);
    private static readonly Color GuideColor = new Color(0.31f, 0.95f, 0.85f, 0.9f);
    private static readonly Color BackColor = new Color(0.07f, 0.075f, 0.08f);
    private static readonly Rect WholeFrame = new Rect(0f, 0f, 1f, 1f);
    //순서는 CardType 값과 같다 (None = 전체)
    private static readonly string[] CardTypeLabels = { "전체 카드", "일반", "시그니쳐", "골든글러브" };

    [SerializeField] private string _photoKey;
    //아직 저장하지 않은 자리. 스크립트를 다시 컴파일해도 남는다
    [SerializeField] private PhotoPlacement _unsaved = PhotoPlacement.Identity;
    [SerializeField] private string _search = string.Empty;
    [SerializeField] private string _team = AllTeams;
    [SerializeField] private CardType _cardType = CardType.None;
    [SerializeField] private bool _showsGuide = true;
    [SerializeField] private Vector2 _listScroll;

    private readonly List<PlayerPhoto> _players = new List<PlayerPhoto>();
    private readonly List<PlayerPhoto> _shownPlayers = new List<PlayerPhoto>();
    private string[] _teams = { AllTeams };
    private PhotoCardPreview _preview;
    //지금 카드에 보이는 자리. 저장하는 동안에도 옮긴 모습 그대로 보여 준다
    private PhotoPlacement _placement = PhotoPlacement.Identity;
    private bool _needsRender;
    private float _listHeight;
    private bool _loadingCutout;
    private string _message;
    private MessageType _messageType;

    private void OnEnable()
    {
        minSize = new Vector2(640f, 620f);
        saveChangesMessage = "옮긴 사진 위치를 저장하지 않았습니다. 저장할까요?";
        PhotoPipelineRunner.CutoutFinished += OnCutoutFinished;
        PhotoPipelineRunner.SaveFinished += OnSaveFinished;
        LoadPlayers();
        Place(_unsaved);
    }

    private void OnDisable()
    {
        PhotoPipelineRunner.CutoutFinished -= OnCutoutFinished;
        PhotoPipelineRunner.SaveFinished -= OnSaveFinished;
        PhotoPipelineRunner.CancelCutout();
        _preview?.Dispose();
        _preview = null;
    }

    private void OnGUI()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorGUILayout.HelpBox("플레이를 멈추면 사진 위치를 조정할 수 있습니다", MessageType.Info);
            return;
        }

        if (_preview == null && !string.IsNullOrEmpty(_photoKey))
            LoadSelected();

        HandleShortcuts();

        Rect listRect = new Rect(0f, 0f, ListWidth, position.height);
        Rect workRect = new Rect(ListWidth, 0f, position.width - ListWidth, position.height);

        DrawPlayerList(listRect);

        if (string.IsNullOrEmpty(_photoKey) || _preview == null)
        {
            GUI.Label(workRect, "왼쪽에서 선수를 고르세요", EditorStyles.centeredGreyMiniLabel);
            return;
        }

        DrawPreview(new Rect(workRect.x, workRect.y, workRect.width, workRect.height - ToolbarHeight));
        DrawToolbar(new Rect(workRect.x + 10f, workRect.yMax - ToolbarHeight, workRect.width - 20f, ToolbarHeight));
    }

    /// <summary>
    /// 창을 연다
    /// </summary>
    [MenuItem("Tools/BaseBallManager/사진 위치 조정", false, 0)]
    public static void Open()
    {
        GetWindow<PhotoAdjustWindow>("사진 위치 조정");
    }

    /// <summary>
    /// 옮긴 자리를 저장한다. 사진 만들기는 뒤에서 이어지고 그동안 다른 선수를 고를 수 있다
    /// </summary>
    public override void SaveChanges()
    {
        PhotoPipelineRunner.RequestSave(_photoKey, _placement);
        ShowMessage(SavingMessage, MessageType.Info);
        _unsaved = PhotoPlacement.Identity;
        base.SaveChanges();
    }

    /// <summary>
    /// 이 선수의 사진을 연다. 저장하지 않은 자리는 버린다
    /// </summary>
    public void Select(string photoKey)
    {
        _photoKey = photoKey;
        Place(PhotoPlacement.Identity);
        LoadSelected();
    }

    //사진이 있는 선수를 팀 · 이름 순으로 모은다
    private void LoadPlayers()
    {
        CardCSVLoader loader = new CardCSVLoader();
        Dictionary<string, PlayerPhoto> byPhotoKey = new Dictionary<string, PlayerPhoto>(1024);

        foreach (HitterMasterData hitter in loader.LoadHitters())
            AddCard(byPhotoKey, hitter);

        foreach (PitcherMasterData pitcher in loader.LoadPitchers())
            AddCard(byPhotoKey, pitcher);

        SortedSet<string> teams = new SortedSet<string>(StringComparer.Ordinal);

        _players.Clear();

        foreach (PlayerPhoto player in byPhotoKey.Values)
        {
            if (!File.Exists(GetPhotoPath(player.PhotoKey)))
                continue;

            _players.Add(player);
            teams.Add(player.TeamName);
        }

        _players.Sort(ComparePlayer);
        _teams = new string[teams.Count + 1];
        _teams[0] = AllTeams;
        teams.CopyTo(_teams, 1);
        FilterPlayers();
    }

    //검색어 · 팀 · 카드 종류에 맞는 선수만 목록에 남긴다
    private void FilterPlayers()
    {
        string search = _search.Trim();

        _shownPlayers.Clear();

        foreach (PlayerPhoto player in _players)
        {
            if (_team != AllTeams && player.TeamName != _team)
                continue;

            if (_cardType != CardType.None && player.ListedType != _cardType)
                continue;

            if (search.Length == 0 || player.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                _shownPlayers.Add(player);
        }
    }

    //고른 선수의 카드를 띄운다. 지금 게임 사진을 먼저 보여 주고, 틀 바깥까지 있는 누끼는 뒤에서 불러온다
    private void LoadSelected()
    {
        PhotoPipelineRunner.CancelCutout();
        _loadingCutout = false;
        _message = null;
        _needsRender = true;

        PlayerPhoto player = _players.Find(candidate => candidate.PhotoKey == _photoKey);

        if (player == null)
        {
            _photoKey = null;
            return;
        }

        _preview ??= new PhotoCardPreview();
        _preview.SetCard(player.GetCard(_cardType) ?? player.GetCard(CardType.None));
        _preview.TryLoadPicture(GetPhotoPath(_photoKey), WholeFrame, true);

        if (PhotoPipelineRunner.IsSaving(_photoKey))
        {
            ShowMessage(SavingMessage, MessageType.Info);
            return;
        }

        _loadingCutout = true;
        PhotoPipelineRunner.RequestCutout(_photoKey);
    }

    //누끼가 오면 옮긴 자리는 그대로 두고 그림만 바꿔 끼운다
    private void OnCutoutFinished(string photoKey, string error)
    {
        if (photoKey != _photoKey)
            return;

        _loadingCutout = false;

        if (error == null && !TryLoadCutout())
            error = "누끼 파일을 읽지 못했습니다";

        if (error != null)
            ShowMessage(error, MessageType.Error);

        _needsRender = true;
        Repaint();
    }

    //PhotoPipeline/cutout 의 키.json(차지하는 칸) · 키.png(누끼)
    private bool TryLoadCutout()
    {
        string path = Path.Combine(PhotoPipelineRunner.PipelineFolder, "cutout", _photoKey);

        if (!File.Exists(path + ".json"))
            return false;

        CutoutInfo info = JsonUtility.FromJson<CutoutInfo>(File.ReadAllText(path + ".json"));

        return _preview.TryLoadPicture(path + ".png", info.ToCell(), false);
    }

    //저장이 끝나면 저장된 사진이 새 기준이 된다. 실패하면 옮긴 자리를 남겨 다시 저장할 수 있게 한다
    private void OnSaveFinished(string photoKey, string error)
    {
        if (photoKey != _photoKey)
            return;

        if (error != null)
        {
            Place(_placement);
            ShowMessage(error, MessageType.Error);
        }
        else
        {
            Select(photoKey);
            ShowMessage("저장했습니다. 게임 사진이 바뀌었습니다", MessageType.Info);
        }

        Repaint();
    }

    //F = 저장, W · S = 목록에서 위 · 아래 선수. 검색어나 숫자를 적는 중에는 글자로 둔다
    private void HandleShortcuts()
    {
        Event current = Event.current;

        if (current.type != EventType.KeyDown || EditorGUIUtility.editingTextField)
            return;

        switch (current.keyCode)
        {
            case KeyCode.F:
                if (hasUnsavedChanges)
                    SaveChanges();

                break;

            case KeyCode.W:
                SelectNeighbor(-1);
                break;

            case KeyCode.S:
                SelectNeighbor(1);
                break;

            default:
                return;
        }

        current.Use();
        Repaint();
    }

    //목록에서 step 만큼 떨어진 선수로 넘어가고, 그 줄이 보이게 목록을 굴린다
    private void SelectNeighbor(int step)
    {
        int index = _shownPlayers.FindIndex(player => player.PhotoKey == _photoKey);
        int next = Mathf.Clamp(index + step, 0, _shownPlayers.Count - 1);

        if (_shownPlayers.Count == 0 || next == index || !ConfirmLeave())
            return;

        Select(_shownPlayers[next].PhotoKey);
        _listScroll.y = Mathf.Clamp(_listScroll.y, (next + 1) * RowHeight - _listHeight, next * RowHeight);
    }

    //검색 · 팀 · 카드 종류 고르기 · 선수 목록. 수백 줄이라 보이는 줄만 그린다
    private void DrawPlayerList(Rect rect)
    {
        GUI.Box(rect, GUIContent.none, EditorStyles.helpBox);

        Rect searchRect = new Rect(rect.x + 8f, rect.y + 8f, rect.width - 16f, 18f);
        Rect teamRect = new Rect(searchRect.x, searchRect.yMax + 6f, searchRect.width, 18f);
        Rect typeRect = new Rect(searchRect.x, teamRect.yMax + 6f, searchRect.width, 18f);
        Rect countRect = new Rect(searchRect.x, typeRect.yMax + 4f, searchRect.width, 16f);

        EditorGUI.BeginChangeCheck();
        _search = EditorGUI.TextField(searchRect, _search, EditorStyles.toolbarSearchField);
        _team = _teams[EditorGUI.Popup(teamRect, Mathf.Max(0, Array.IndexOf(_teams, _team)), _teams)];
        _cardType = (CardType)EditorGUI.Popup(typeRect, (int)_cardType, CardTypeLabels);

        if (EditorGUI.EndChangeCheck())
        {
            FilterPlayers();
            _listScroll = Vector2.zero;
        }

        GUI.Label(countRect, $"{_shownPlayers.Count}명", EditorStyles.miniLabel);

        Rect viewRect = new Rect(rect.x + 2f, countRect.yMax + 4f, rect.width - 4f, rect.yMax - countRect.yMax - 8f);
        Rect contentRect = new Rect(0f, 0f, viewRect.width - 16f, _shownPlayers.Count * RowHeight);

        _listHeight = viewRect.height;
        _listScroll = GUI.BeginScrollView(viewRect, _listScroll, contentRect, false, true);

        int first = Mathf.Max(0, Mathf.FloorToInt(_listScroll.y / RowHeight));
        int last = Mathf.Min(_shownPlayers.Count, Mathf.CeilToInt((_listScroll.y + viewRect.height) / RowHeight));

        for (int i = first; i < last; i++)
            DrawPlayerRow(new Rect(0f, i * RowHeight, contentRect.width, RowHeight), _shownPlayers[i]);

        GUI.EndScrollView();
    }

    //목록 한 줄. 누르면 그 선수로 넘어간다
    private void DrawPlayerRow(Rect rect, PlayerPhoto player)
    {
        bool isSelected = player.PhotoKey == _photoKey;

        if (isSelected)
            EditorGUI.DrawRect(rect, GUI.skin.settings.selectionColor);

        string label = player.GetCard(CardType.GoldenGlove) != null ? player.Name + " (골글)" : player.Name;

        GUI.Label(new Rect(rect.x + 8f, rect.y, rect.width - 60f, rect.height), label, SettingsEditorStyle.RowLabel);
        GUI.Label(new Rect(rect.xMax - 50f, rect.y, 46f, rect.height), player.TeamName, SettingsEditorStyle.Unit);

        if (Event.current.type != EventType.MouseDown || !rect.Contains(Event.current.mousePosition))
            return;

        Event.current.Use();
        GUIUtility.keyboardControl = 0;

        if (!isSelected && ConfirmLeave())
            Select(player.PhotoKey);
    }

    //저장하지 않은 자리가 있으면 먼저 묻는다. 넘어가도 되면 true
    private bool ConfirmLeave()
    {
        if (!hasUnsavedChanges)
            return true;

        int answer = EditorUtility.DisplayDialogComplex("사진 위치 조정", saveChangesMessage, "저장", "취소", "버리기");

        if (answer == 0)
            SaveChanges();

        return answer != 1;
    }

    //카드 미리보기와 끌기 · 휠
    private void DrawPreview(Rect area)
    {
        float scale = Mathf.Min(area.width / PhotoCardPreview.Width, area.height / PhotoCardPreview.Height);
        Vector2 size = new Vector2(PhotoCardPreview.Width, PhotoCardPreview.Height) * scale;
        Rect previewRect = new Rect(area.center - size * 0.5f, size);

        if (!PhotoPipelineRunner.IsSaving(_photoKey))
            HandleInput(previewRect);

        if (Event.current.type != EventType.Repaint)
            return;

        if (_needsRender)
        {
            _needsRender = false;
            _preview.Render(_placement);
        }

        EditorGUI.DrawRect(area, BackColor);
        GUI.DrawTexture(previewRect, _preview.Result, ScaleMode.StretchToFill, false);

        if (_showsGuide)
            DrawGuides(previewRect);
    }

    //끌면 옮기고, 휠은 마우스가 있는 자리를 축으로 키운다
    private void HandleInput(Rect previewRect)
    {
        Event current = Event.current;
        Rect photoRect = PhotoCardPreview.GetPhotoRect(previewRect);
        int controlId = GUIUtility.GetControlID(FocusType.Passive);

        switch (current.GetTypeForControl(controlId))
        {
            case EventType.MouseDown when current.button == 0 && previewRect.Contains(current.mousePosition):
                GUIUtility.hotControl = controlId;
                GUIUtility.keyboardControl = 0;
                current.Use();
                break;

            case EventType.MouseDrag when GUIUtility.hotControl == controlId:
                Place(_placement.Move(current.delta / photoRect.size));
                current.Use();
                break;

            case EventType.MouseUp when GUIUtility.hotControl == controlId:
                GUIUtility.hotControl = 0;
                current.Use();
                break;

            case EventType.ScrollWheel when previewRect.Contains(current.mousePosition):
                Vector2 pivot = (current.mousePosition - photoRect.position) / photoRect.size;

                Place(_placement.ZoomAt(pivot, _placement.Zoom * Mathf.Pow(WheelZoomBase, -current.delta.y)));
                current.Use();
                break;
        }
    }

    //새 자리로 바꾸고 다시 그린다
    private void Place(PhotoPlacement placement)
    {
        _placement = placement;
        _unsaved = placement;
        _message = null;
        _needsRender = true;
        hasUnsavedChanges = !placement.IsIdentity;
        Repaint();
    }

    //다른 카드들의 보통 머리 끝 · 눈 높이
    private static void DrawGuides(Rect previewRect)
    {
        Rect photoRect = PhotoCardPreview.GetPhotoRect(previewRect);
        Rect cardRect = PhotoCardPreview.GetCardRect(previewRect);

        DrawGuide(cardRect, photoRect.y + photoRect.height * UsualHeadTop, "보통 머리 끝");
        DrawGuide(cardRect, photoRect.y + photoRect.height * UsualEyeLine, "보통 눈높이");
    }

    //카드 폭만큼 가로 점선 하나와 이름
    private static void DrawGuide(Rect cardRect, float y, string label)
    {
        Color previous = GUI.color;

        Handles.color = GuideColor;
        Handles.DrawDottedLine(new Vector3(cardRect.x, y), new Vector3(cardRect.xMax, y), 3f);
        GUI.color = GuideColor;
        GUI.Label(new Rect(cardRect.xMax - 78f, y + 1f, 76f, 16f), label, EditorStyles.whiteMiniLabel);
        GUI.color = previous;
    }

    //크기 · 기준선 · 되돌리기 · 저장
    private void DrawToolbar(Rect rect)
    {
        GUILayout.BeginArea(rect);
        GUILayout.Space(6f);

        using (new EditorGUI.DisabledScope(PhotoPipelineRunner.IsSaving(_photoKey)))
        {
            EditorGUI.BeginChangeCheck();

            float percent = EditorGUILayout.Slider("크기 (%)", _placement.Zoom * 100f,
                PhotoPlacement.MinZoom * 100f, PhotoPlacement.MaxZoom * 100f);

            if (EditorGUI.EndChangeCheck())
                Place(_placement.ZoomAt(SliderPivot, percent * 0.01f));

            EditorGUILayout.BeginHorizontal();
            _showsGuide = EditorGUILayout.ToggleLeft("기준선", _showsGuide, GUILayout.Width(70f));
            GUILayout.Label("끌기 = 이동 · 휠 = 크기 · F = 저장 · W / S = 위 / 아래 선수", EditorStyles.miniLabel);
            GUILayout.FlexibleSpace();

            using (new EditorGUI.DisabledScope(!hasUnsavedChanges))
            {
                if (GUILayout.Button("되돌리기", GUILayout.Width(80f), GUILayout.Height(24f)))
                    Place(PhotoPlacement.Identity);

                if (GUILayout.Button("저장", GUILayout.Width(100f), GUILayout.Height(24f)))
                    SaveChanges();
            }

            EditorGUILayout.EndHorizontal();
        }

        if (_message != null)
            EditorGUILayout.HelpBox(_message, _messageType);
        else if (_loadingCutout)
            EditorGUILayout.HelpBox("카드 밖으로 잘린 부분까지 불러오는 중입니다 (선수마다 처음 한 번 20초쯤). 그동안 옮겨도 됩니다", MessageType.Info);

        GUILayout.EndArea();
    }

    //아래쪽에 띄울 안내
    private void ShowMessage(string message, MessageType type)
    {
        _message = message;
        _messageType = type;
    }

    //같은 사진을 쓰는 카드끼리 한 사람으로 묶는다
    private static void AddCard(Dictionary<string, PlayerPhoto> byPhotoKey, CardMasterData card)
    {
        if (!byPhotoKey.TryGetValue(card.PhotoKey, out PlayerPhoto player))
            byPhotoKey[card.PhotoKey] = player = new PlayerPhoto(card);

        player.Add(card);
    }

    //팀 → 이름 순
    private static int ComparePlayer(PlayerPhoto a, PlayerPhoto b)
    {
        int byTeam = string.CompareOrdinal(a.TeamName, b.TeamName);

        return byTeam != 0 ? byTeam : string.CompareOrdinal(a.Name, b.Name);
    }

    //게임에 들어간 사진 파일
    private static string GetPhotoPath(string photoKey)
    {
        return Path.Combine(Application.dataPath, "Resources", "Photos", photoKey + ".png");
    }

    /// <summary>
    /// 사진 1장과 그 사진을 쓰는 카드들. 일반 · 시그니쳐가 한 사진을 함께 쓴다
    /// </summary>
    private sealed class PlayerPhoto
    {
        public string PhotoKey { get; }
        public string Name { get; }
        public string TeamName { get; }

        /// <summary>
        /// 목록에서 이 사진이 나올 카드 종류. 일반 · 시그니쳐가 함께 쓰는 사진은 일반에만 나온다
        /// </summary>
        public CardType ListedType { get; private set; }

        //CardType 값마다 가장 최근 연도 카드. None 칸은 종류를 가리지 않은 가장 최근 카드
        private readonly CardMasterData[] _latest = new CardMasterData[CardTypeLabels.Length];

        public PlayerPhoto(CardMasterData card)
        {
            PhotoKey = card.PhotoKey;
            Name = card.Name;
            TeamName = card.TeamName;
        }

        /// <summary>
        /// 이 사진을 쓰는 카드를 더한다
        /// </summary>
        public void Add(CardMasterData card)
        {
            KeepLatest(CardType.None, card);
            KeepLatest(card.CardType, card);

            if (ListedType == CardType.None || card.CardType < ListedType)
                ListedType = card.CardType;
        }

        /// <summary>
        /// 그 종류의 가장 최근 카드 (None = 전체). 없으면 null
        /// </summary>
        public CardMasterData GetCard(CardType cardType)
        {
            return _latest[(int)cardType];
        }

        //더 최근 연도면 바꾼다
        private void KeepLatest(CardType slot, CardMasterData card)
        {
            CardMasterData kept = _latest[(int)slot];

            if (kept == null || card.Year > kept.Year)
                _latest[(int)slot] = card;
        }
    }

    /// <summary>
    /// 누끼가 지금 사진 틀에서 차지하는 칸 (build_photos.py 가 cutout/키.json 에 적는다)
    /// </summary>
    [Serializable]
    private sealed class CutoutInfo
    {
        public float X;
        public float Y;
        public float Width;
        public float Height;

        /// <summary>
        /// 저장된 사진 틀 비율의 칸
        /// </summary>
        public Rect ToCell()
        {
            return new Rect(X, Y, Width, Height);
        }
    }
}
