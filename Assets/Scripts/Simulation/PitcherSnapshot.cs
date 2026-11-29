/// <summary>
/// 강화·훈련이 반영된 투수 최종 스탯. 경기 시작 전 한 번만 계산해 주입한다
/// </summary>
public readonly struct PitcherSnapshot
{
    public int InstanceId { get; }
    public string Name { get; }
    public int Year { get; }            //카드 년도. 화면 표기용
    public string DisplayName { get; }  //중계 · 기록 표기 (`이름 '연도`)
    public string Position { get; }     //CSV 표기 그대로 ("SP", "RP", "CP")

    public int Velo { get; }
    public int Stuff { get; }
    public int Control { get; }
    public int Stamina { get; }

    /// <summary>
    /// 표기용 능력치. 최종 4스탯의 평균(내림)이라 강화·훈련이 이미 반영돼 있다
    /// </summary>
    public int OVR => (Velo + Stuff + Control + Stamina) / StatCount;

    private const int StatCount = 4;

    public PitcherSnapshot(int instanceId, string name, int year, string position,
        int velo, int stuff, int control, int stamina)
    {
        InstanceId = instanceId;
        Name = name;
        Year = year;
        DisplayName = PlayerLabelFormat.NameWithYear(name, year);
        Position = position;
        Velo = velo;
        Stuff = stuff;
        Control = control;
        Stamina = stamina;
    }

    /// <summary>
    /// 구속 · 구위 · 제구만 바꾼 사본. 이름 표기는 원본 것을 그대로 써서 새로 만들지 않는다
    /// </summary>
    public PitcherSnapshot WithPitchStats(int velo, int stuff, int control)
    {
        return new PitcherSnapshot(this, velo, stuff, control);
    }

    //문자열을 다시 만들지 않는 복사 생성자. 피로 반영본이 타석마다 만들어지므로 할당을 없앤다
    private PitcherSnapshot(in PitcherSnapshot source, int velo, int stuff, int control)
    {
        InstanceId = source.InstanceId;
        Name = source.Name;
        Year = source.Year;
        DisplayName = source.DisplayName;
        Position = source.Position;
        Velo = velo;
        Stuff = stuff;
        Control = control;
        Stamina = source.Stamina;
    }
}
