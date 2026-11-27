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
// 10:51 AM 5/21/2022
// Rajib Chy
using System;
using FSys.Framework;
using System.Threading;
using FSys.Framework.Security.LetsEncrypt;
namespace FSys.WCartGen {
    internal interface ICartGenerator : IDisposable {
        bool IsExited { get; }
        bool Start( );
        void Stop( );
        bool Wait( int millisecondsDelay );
        bool IsCancellationRequested { get; }
    }
    internal class WCartGenBase : ICartGenerator {
        private Thread _th;
        private long _isExited = 0;
        protected readonly ILogger _logger;
        protected readonly IAppConfig _config;
        protected readonly Arguments _arguments;
        private readonly bool _isService = false;
        public bool IsExited => Interlocked.Read( ref _isExited ) != 0;
        protected readonly CancellationTokenSource _tokenSource;
        public WCartGenBase( Arguments arguments, bool isService, CancellationToken token ) {
            _arguments = arguments; _tokenSource = CancellationTokenSource.CreateLinkedTokenSource( token );
            _config = AcmeWrapper.GetConfig( email: _arguments.Email, configKey: arguments.ConfigKey );
            _logger = CertSvcWorker.CreateLogger( "gen" ); _isService = isService;
        }
        protected virtual void StartWork( object state ) { }
        public bool Wait( int millisecondsDelay ) => WaitHandler.Wait( millisecondsDelay, _tokenSource.Token );
        public void Stop( ) => Dispose( );
        public void Dispose( ) {
            if ( IsExited ) return;
            _ = Interlocked.Increment( ref _isExited );
            ThreadSafe.DisposeToken( _tokenSource );
            ThreadSafe.ExitThread( _th );
            _logger.Write( $"Stoping {App.Name}!" );
            _logger.Close( );
            GC.SuppressFinalize( this );
            if ( !_isService ) {
                Environment.Exit( Environment.ExitCode );
            }
        }
        public bool IsCancellationRequested => _tokenSource.IsCancellationRequested;
        public bool Start( ) {
            _logger.Write( $"Starting {App.Name}" );
            if ( _config == null ) {
                _logger.Write( string.Format( "No config found for email==>{0}", _arguments.Email ) );
                Stop( );
                return false;
            }
            _th = new Thread( new ParameterizedThreadStart( StartWork ) );
            _th.Start( );
            return true;
        }
    }
}
