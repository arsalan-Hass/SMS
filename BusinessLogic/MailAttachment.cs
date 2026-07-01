using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class MailAttachment
    {

        private MemoryStream stream;
        private string filename;
        private string mediaType;


        public Stream Data { get { return stream; } }

        public string Filename { get { return filename; } }

        public string MediaType { get { return mediaType; } }



        public Attachment File { get { return new Attachment(Data, Filename, MediaType); } }

        public MailAttachment(byte[] data, string filename)
        {
            this.stream = new MemoryStream(data);
            this.filename = filename;
            this.mediaType = MediaTypeNames.Application.Octet;
        }

        public MailAttachment(string data, string filename)
        {
            this.stream = new MemoryStream(System.Text.Encoding.ASCII.GetBytes(data));
            this.filename = filename;
            this.mediaType = MediaTypeNames.Text.Html;
        }

    }
}
