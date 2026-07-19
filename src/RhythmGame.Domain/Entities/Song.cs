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

        // 노트 수 6키 4키
        public int NoteCount {  get; private set; }
        public int NoteCount4 { get; private set; }

        // 무결성 검증용 해시
        public string ChartHash { get; private set; } = string.Empty;

        // 무료곡 여부
        public bool IsFree { get; private set; }

        // 가챠 등급
        public SongRarity Rarity { get; private set; }

        // 실제 플레이 가능한 악보가 있는지
        public bool IsPlayable{ get; private set; }

        private Song() { }

        public static Song Create(
            string title,
            decimal bpm,
            int durationMs,
            int noteCount,
            string chartHash,
            bool isFree,
            SongRarity rarity,
            bool isPlayable,
            int noteCount4 = 0
            )
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.", nameof(title));

            return new Song
            {
                Title = title,
                Bpm = bpm,
                DurationMs = durationMs,
                NoteCount = noteCount,
                ChartHash = chartHash,
                IsFree = isFree,
                Rarity = rarity,
                IsPlayable = isPlayable,
                NoteCount4 = noteCount4
            };
        }

        public static Song Seed(
            int id,
            string title,
            decimal bpm,
            int durationMs,
            int noteCount,
            string chartHash,
            bool isFree,
            SongRarity rarity,
            bool isPlayable,
            int noteCount4 = 0
            )
        {
            return new Song
            {
                Id = id,            // 시드는 Id 명시
                Title = title,
                Bpm = bpm,
                DurationMs = durationMs,
                NoteCount = noteCount,
                ChartHash = chartHash,
                IsFree = isFree,
                Rarity = rarity,
                IsPlayable = isPlayable,
                NoteCount4 = noteCount4
            };
        }

    }
}
