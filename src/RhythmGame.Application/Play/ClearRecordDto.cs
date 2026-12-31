namespace RhythmGame.Application.Play
{
    // 채보(곡 × 키모드 × 난이도) 하나의 내 최고 클리어율(%). 클리어한 적 없는 채보는 목록에 없다.
    public record ClearRecordDto(int SongId, int KeyMode, string Difficulty, double ClearRate);
}
