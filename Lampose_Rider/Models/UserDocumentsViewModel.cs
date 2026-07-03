namespace Lampose_Rider.Models
{
    public class UserDocumentsViewModel
    {
        public int DOCUMENT_ID { get; set; }

        public int USER_ID { get; set; }

        public string DOCUMENT_TYPE { get; set; }

        public string DOCUMENT_NAME { get; set; }

        public string DOCUMENT_URL { get; set; }

        public string DOCUMENT_NUMBER { get; set; }

        public int IS_VERIFIED { get; set; }

        public DateTime? VERIFIED_DATE { get; set; }

        public int VERIFIED_BY { get; set; }

        public string UserType { get; set; }
    }
}
