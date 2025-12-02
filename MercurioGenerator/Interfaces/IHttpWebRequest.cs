using System;
using System.IO;
using System.Net;

namespace MercurioGenerator.Interfaces
{
    public interface IHttpWebRequest
    {
        string Method { get; set; }
        WebHeaderCollection Headers { get; }
        string ContentType { get; set; }
        IHttpWebResponse GetResponse();
    }

    public interface IHttpWebResponse : IDisposable
    {
        Stream GetResponseStream();
    }

    public interface IHttpWebRequestFactory
    {
        IHttpWebRequest Create(Uri uri);
    }
}
