using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Domain.Entities
{
    public class Song
    {
        public int Id { get; private set; }
        
        // 곡 제목
        public string Title { get; private set; } = string.Empty;

        // bpm
        public decimal Bpm { get; private set; }

        // 재생 길이
        public int DurationMs { get; private set; }

        // 노트 수
        public int NoteCount {  get; private set; }

        // 무결성 검증용 해시
        public string ChartHash { get; private set; } = string.Empty;

        // 무료곡 여부
        public bool IsFree { get; private set; }

        // 곡 가격
        public int Price { get; private set; }

        private Song() { }

        public static Song Create(
            string title,
            decimal bpm,
            int durationMs,
            int noteCount,
            string chartHash,
            bool isFree,
            int price
            )
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.", nameof(title));
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.", nameof(price));
            // 무료 곡인데 가격이 붙어있으면 모순 — 도메인 규칙으로 방어
            if (isFree && price > 0)
                throw new ArgumentException("Free song cannot have a price.", nameof(price));


            return new Song
            {
                Title = title,
                Bpm = bpm,
                DurationMs = durationMs,
                NoteCount = noteCount,
                ChartHash = chartHash,
                IsFree = isFree,
                Price = price
            };
        }

    }
}
