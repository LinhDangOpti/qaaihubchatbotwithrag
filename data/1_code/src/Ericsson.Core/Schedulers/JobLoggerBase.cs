using EPiServer.Find.Helpers;
using EPiServer.Framework.Blobs;
using System;
using System.IO;

namespace Ericsson.Core.Schedulers
{
    public class JobLoggerBase : IDisposable
    {
        private readonly IBlobFactory _blobFactory;

        private readonly Blob _blob;
        private readonly Stream _stream;
        private readonly StreamWriter _streamWriter;

        public Blob LogFile => _blob;

        /// <summary>
        /// Do not initialize this class manually. Inject it via dependency injection to get the correct lifetime scope.
        /// </summary>
        /// <param name="blobContainerGuid">The logs will be saved under this folder id.</param>
        /// <param name="blobFactory"></param>
        public JobLoggerBase(Guid blobContainerGuid, IBlobFactory blobFactory)
        {
            _blobFactory = blobFactory;
            Uri blobContainer = Blob.GetContainerIdentifier(blobContainerGuid);
            _blob = _blobFactory.CreateBlob(blobContainer, ".txt");
            _stream = _blob.OpenWrite();
            _streamWriter = new(_stream);
        }

        public void Dispose()
        {
            _streamWriter.Dispose();
            _stream.Dispose();
            GC.SuppressFinalize(this);
        }

        public void WriteLog(string message)
        {
            _streamWriter.WriteLine(DateTime.UtcNow.ToISO8601UTCString() + ":" + message);
            _streamWriter.Flush(); // actually write content to file.
        }
    }
}