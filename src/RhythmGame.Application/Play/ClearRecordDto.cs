namespace RhythmGame.Application.Play
{
    // 채보(곡 × 키모드 × 난이도) 하나의 내 최고 정확도(%, PERFECT 100 · GREAT 66.7 · GOOD 33.3 · MISS 0). 클리어한 적 없는 채보는 목록에 없다.
    public record ClearRecordDto(int SongId, int KeyMode, string Difficulty, double ClearRate);
}
