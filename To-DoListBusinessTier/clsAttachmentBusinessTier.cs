using System;
using System.Data;
using LibraryDataAccess;

namespace To_DoListBusinessTier
{
    public class clsAttachmentBusinessTier
    {
        public struct stAttachment
        {
            public int AttachmentID;
            public int TaskID;
            public string FilePath;
            public string Note;
        }

        public static bool AddAttachment(stAttachment attachment)
        {
            return clsAttachmentsDataTierAccess.AddAttachmentRecordToDB(attachment.TaskID,attachment.FilePath,attachment.Note);
        }
    }
}
