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
// 8:18 PM 9/13/2018 Rajib
// Rajib Chy
namespace FSys.Framework.Security.CloudflareWrapper.Http {
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    interface IWebHttp : IDisposable {
        Task<IWebHttpResponse> GetAsync( string requestUri, Dictionary<string, string> header = null );
        Task<IWebHttpResponse> PostAsync( string requestUri, string postJson, Dictionary<string, string> header = null );
        Task<IWebHttpResponse> DeleteAsync( string requestUri, Dictionary<string, string> header = null );
    }
}
