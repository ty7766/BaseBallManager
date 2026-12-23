using System;
using System.Collections.Generic;

/// <summary>
/// CSV 파일을 읽어 카드 마스터 데이터로 변환한다
/// </summary>
public class CardCSVLoader
{
    private const string HitterResourcePath = "Data/HitterCards";
    private const string PitcherResourcePath = "Data/PitcherCards";

    //cardId만 미리 끊어 두고 아직 선수를 넣지 않은 행은 이름이 비어 있다
    private const string NameColumn = "name";

    //선수 사진 파일 이름. 아직 시트에 없을 수 있어 없으면 빈 값으로 둔다
    private const string PhotoColumn = "photo";

    /// <summary>
    /// 타자 카드 전체. 파일을 못 읽으면 빈 목록
    /// </summary>
    public List<HitterMasterData> LoadHitters()
    {
        return CsvReader.Load(HitterResourcePath, NameColumn, ParseHitter);
    }

    /// <summary>
    /// 투수 카드 전체. 파일을 못 읽으면 빈 목록
    /// </summary>
    public List<PitcherMasterData> LoadPitchers()
    {
        return CsvReader.Load(PitcherResourcePath, NameColumn, ParsePitcher);
    }

    //타자 1행 파싱
    private static HitterMasterData ParseHitter(CsvRow row)
    {
        return new HitterMasterData(
            row.GetInt("cardId"), row.GetString(NameColumn), row.GetString("team"), row.GetInt("year"),
            ParseCardType(row.GetString("cardType"), row), ParseCardGrade(row.GetString("grade"), row),
            row.GetString("position"),
            row.GetInt("power"), row.GetInt("contact"), row.GetInt("run"), row.GetInt("defense"),
            row.GetInt("OVR"), row.GetOptionalString(PhotoColumn));
    }

    //투수 1행 파싱
    private static PitcherMasterData ParsePitcher(CsvRow row)
    {
        return new PitcherMasterData(
            row.GetInt("cardId"), row.GetString(NameColumn), row.GetString("team"), row.GetInt("year"),
            ParseCardType(row.GetString("cardType"), row), ParseCardGrade(row.GetString("grade"), row),
            row.GetString("position"),
            row.GetInt("velo"), row.GetInt("stuff"), row.GetInt("control"), row.GetInt("stamina"),
            row.GetInt("OVR"), row.GetOptionalString(PhotoColumn));
    }

    //카드 종류 분류
    private static CardType ParseCardType(string value, CsvRow row) => value switch
    {
        "N" => CardType.Normal,
        "S" => CardType.Signature,
        "G" or "GG" => CardType.GoldenGlove,
        _ => throw new ArgumentException(row.Describe($"알 수 없는 cardType: '{value}'"))
    };

    //카드 등급 분류
    private static CardGrade ParseCardGrade(string value, CsvRow row) => value switch
    {
        "3" => CardGrade.Star3,
        "4" => CardGrade.Star4,
        "5" => CardGrade.Star5,
        _ => throw new ArgumentException(row.Describe($"알 수 없는 grade: '{value}'"))
    };
}
