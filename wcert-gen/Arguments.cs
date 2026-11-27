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
// 10:38 AM 5/21/2022
// Rajib Chy
using System;
using FSys.Framework;
namespace FSys.WCartGen {
    public class Arguments {
        public string Email { get; set; }
        public string Web { get; set; }
        public bool ForceRenew { get; set; }
        public string AcmeApiServer { get; set; }
        public string ConfigKey { get; set; }
        public static Arguments Parse( string[] args ) {
            if ( !App.UserInteractive ) return null;
            if ( args == null || args.Length == 0 ) {
                Console.WriteLine( "Null Argument..." );
                PrintHelp( );
                return null;
            }
            var argv = ThreadSafe.ParseArgument( args );
            if ( argv == null || argv.Count == 0 ) {
                PrintHelp( );
                return null;
            }
            return new( ) {
                Web = argv.TryGetValue( "w" ),
                Email = argv.TryGetValue( "e" ),
                ConfigKey = argv.TryGetValue( "c" ) ?? "test",
                ForceRenew = argv.TryGetValue( "fr" )?.ToLower( ) == "y",
                AcmeApiServer = argv.TryGetValue( "api" )
            };
        }
        public static void PrintHelp( ) {
            if ( !App.UserInteractive ) return;
            string newLine = new( '-', 30 );
            Console.WriteLine( newLine );
            Console.WriteLine( "-api Acme API server. e.g. LetsEncryptV2" );
            Console.WriteLine( "-c App configuration key. e.g. test" );
            Console.WriteLine( "-e myemail@mydomain.com --> Authorization Email" );
            Console.WriteLine( "-w *.mydomain.com --> Need Generate Certificate" );
            Console.WriteLine( "-fr y/n ---> Force Renew" );
            Console.WriteLine( newLine );
        }
    }
}
