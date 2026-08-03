using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Domain.Entities
{

    // 곡 등급
    public enum SongRarity
    {
        R = 1,
        SR = 2,
        SSR = 3
    }

    public class Song
    {
        public int Id { get; private set; }
        
        // 곡 제목
        public string Title { get; private set; } = string.Empty;

        // bpm
        public decimal Bpm { get; private set; }

        // 재생 길이
        public int DurationMs { get; private set; }

        // 무료곡 여부
        public bool IsFree { get; private set; }

        // 가챠 등급
        public SongRarity Rarity { get; private set; }

        // 실제 플레이 가능한 악보가 있는지
        public bool IsPlayable{ get; private set; }

        // 이 곡에 딸린 채보들. 키모드 × 난이도 조합마다 한 장.
        // 노트 수와 해시는 곡이 아니라 채보에 붙는다.
        // setter가 없으므로 EF가 규칙에 따라 _charts 백킹 필드로 채운다.
        private readonly List<SongChart> _charts = new();
        public IReadOnlyCollection<SongChart> Charts => _charts;

        private Song() { }

        public static Song Create(
            string title,
            decimal bpm,
            int durationMs,
            bool isFree,
            SongRarity rarity,
            bool isPlayable
            )
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.", nameof(title));

            return new Song
            {
                Title = title,
                Bpm = bpm,
                DurationMs = durationMs,
                IsFree = isFree,
                Rarity = rarity,
                IsPlayable = isPlayable
            };
        }

        public static Song Seed(
            int id,
            string title,
            decimal bpm,
            int durationMs,
            bool isFree,
            SongRarity rarity,
            bool isPlayable
            )
        {
            return new Song
            {
                Id = id,            // 시드는 Id 명시
                Title = title,
                Bpm = bpm,
                DurationMs = durationMs,
                IsFree = isFree,
                Rarity = rarity,
                IsPlayable = isPlayable
            };
        }

        // 해당 키모드·난이도의 채보. 없으면 null (그 조합은 아직 만들지 않은 것).
        // 이미 로드된 컬렉션을 뒤지므로 리포지토리에서 Include(s => s.Charts)가 필수다.
        public SongChart? FindChart(int keyMode, SongDifficulty difficulty)
        {
            return _charts.FirstOrDefault(c => c.KeyMode == keyMode && c.Difficulty == difficulty);
        }
    }
}
