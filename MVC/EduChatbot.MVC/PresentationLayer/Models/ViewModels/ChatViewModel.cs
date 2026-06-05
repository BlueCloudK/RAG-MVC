using System.Collections.Generic;
using ServiceLayer.Models;

namespace PresentationLayer.Models.ViewModels
{
    public class ChatViewModel
    {
        public SubjectDto? CurrentSubject { get; set; }
        public ChatSessionDto? CurrentSession { get; set; }
        public IEnumerable<ChatSessionSummaryDto>? ChatSessions { get; set; }
        public int ActiveSessionId { get; set; }
        public IEnumerable<DocumentDto>? CurrentDocuments { get; set; }
        public IEnumerable<SubjectMembershipAdminDto>? SubjectMembers { get; set; }
        public IEnumerable<SubjectMemberOptionDto>? AvailableSubjectMembers { get; set; }
        public bool CanManageSubject { get; set; }
        public bool CanUploadDocuments { get; set; }
        public bool CanDeleteDocuments { get; set; }
        public bool CanDeleteSubject { get; set; }
        public string ActiveTab { get; set; } = "chat";
    }
}
