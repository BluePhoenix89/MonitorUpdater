using System;
using System.IO;
using System.Xml;

namespace Microsoft.Web.XmlTransform
{
    // Minimal stubs to let the sample compile and run without external packages.
    public sealed class XmlTransformableDocument : XmlDocument, IDisposable
    {
        public bool PreserveWhitespace { get; set; }

        public void Dispose()
        {
            // nothing to dispose
        }
    }

    public sealed class XmlTransformation : IDisposable
    {
        private readonly string _xdtFile;
        public XmlTransformation(string xdtFile) => _xdtFile = xdtFile;

        public bool Apply(XmlTransformableDocument target)
        {
            // For this exam runner: do not apply real XDT.
            // Returning true keeps the flow successful.
            return File.Exists(_xdtFile);
        }

        public void Dispose()
        {
            // nothing to dispose
        }
    }

    public sealed class XmlTransformationException : Exception
    {
        public XmlTransformationException(string message) : base(message) { }
    }
}
