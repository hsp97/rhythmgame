namespace RhythmGame.Domain.Play
{
    public record PlayValidation(bool IsValid, string? Reason);
    public class PlayResultValidator
    {
        public PlayValidation Validate(
            int perfect, int great, int good, int miss, int maxCombo, int noteCount
            )
        {
            if(perfect < 0 || great < 0 || good < 0 || miss < 0 || maxCombo < 0)
            {
                return new PlayValidation(false, "cannot_access_minus");
            }

            if( perfect+great+good+miss != noteCount)
            {
                return new PlayValidation(false, "summary_mismatch");
            }

            if( maxCombo > noteCount)
            {
                return new PlayValidation(false, "overcount_note_count");
            }

            return new PlayValidation(true, null);
        }
    }
}
