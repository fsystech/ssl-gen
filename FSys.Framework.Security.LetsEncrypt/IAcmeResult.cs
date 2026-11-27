#region Copyright
/*
* MIT License
* 
* Copyright (c) FSys Tech Ltd.
*
* Permission is hereby granted, free of charge, to any person obtaining a copy
* of this software and associated documentation files (the "Software"), to deal
* in the Software without restriction, including without limitation the rights
* to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
* copies of the Software, and to permit persons to whom the Software is
* furnished to do so, subject to the following conditions:
*
* The above copyright notice and this permission notice shall be included in all
* copies or substantial portions of the Software.
*
* THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
* IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
* FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
* AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
* LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
* OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
* SOFTWARE.
*/
#endregion
namespace FSys.Framework.Security.LetsEncrypt {
    using System.Security.Cryptography.X509Certificates;
    public enum TaskType {
        NOTHING = 0,
        ADD_DNS_TEXT = 1,
        DOWNLOAD_CERT = 2,
        INSTALL_CERT = 3
    }
    public interface IOrderResult {
        X509Certificate2 oldCertificate { get; set; }
        TaskType taskType { get; set; }
        string dnsText { get; set; }
        bool success { get; set; }
        string errorDescription { get; set; }
    }
    public class OrderResult : IOrderResult {
        public X509Certificate2 oldCertificate { get; set; }
        public TaskType taskType { get; set; }
        public string dnsText { get; set; }
        public bool success { get; set; }
        public string errorDescription { get; set; }
    }
    public interface IAcmeResult {
        string Domain { get; set; }
        X509Certificate2 Certificate2 { get; set; }
        string PemKey { get; set; }
        string Email { get; set; }
        bool Success { get; set; }
        string ErrorDescription { get; set; }
    }
}
