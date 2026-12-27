namespace BE_DotNet8.Entities.Enums
{
    public class QuestionConstants
    {
        public const string Pending = "Pending";
        public const string Suggested = "Suggested";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string NeedsManualReview = "NeedsManualReview";

        public static readonly HashSet<string> All =
        [
            Pending, Suggested, Approved, Rejected, NeedsManualReview
        ];
    }
}
