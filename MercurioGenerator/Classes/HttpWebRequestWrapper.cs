using MercurioGenerator.Interfaces;
using System;
using System.IO;
using System.Net;

namespace MercurioGenerator.Classes
{
    public class HttpWebRequestWrapper : IHttpWebRequest
    {
        private readonly HttpWebRequest _request;

        public HttpWebRequestWrapper(HttpWebRequest request)
        {
            _request = request;
        }

        public string Method
        {
            get => _request.Method;
            set => _request.Method = value;
        }

        public WebHeaderCollection Headers => _request.Headers;

        public string ContentType
        {
            get => _request.ContentType;
            set => _request.ContentType = value;
        }

        public IHttpWebResponse GetResponse()
        {
            return new HttpWebResponseWrapper((HttpWebResponse)_request.GetResponse());
        }
    }

    public class HttpWebResponseWrapper : IHttpWebResponse
    {
        private readonly HttpWebResponse _response;

        public HttpWebResponseWrapper(HttpWebResponse response)
        {
            _response = response;
        }

        public Stream GetResponseStream()
        {
            return _response.GetResponseStream();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _response?.Dispose();
            }
        }
    }

    public class HttpWebRequestFactory : IHttpWebRequestFactory
    {
        public IHttpWebRequest Create(Uri uri)
        {
            return new HttpWebRequestWrapper((HttpWebRequest)WebRequest.Create(uri));
        }
    }
}
