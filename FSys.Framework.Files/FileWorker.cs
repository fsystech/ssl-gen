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
// 7:50 PM 9/15/2018 Rajib
// Rajib Chy
using System;
using System.IO;
using System.Text;
using System.Runtime.Serialization.Formatters.Binary;
namespace FSys.Framework.Files {
    public class FileWorker {
        public FileWorker( ) { }
        public static void CreateDirectory( string dir ) {
            if ( !Directory.Exists( dir ) ) {
                Directory.CreateDirectory( dir );
            }
        }
        public static string GetDirectoryName( string absolute ) {
            if ( string.IsNullOrEmpty( absolute ) ) return null;
            return Path.GetDirectoryName( absolute );
        }
        public static void DeleteFile( string absolute ) {
            if ( !string.IsNullOrEmpty( absolute ) ) {
                if ( File.Exists( absolute ) ) {
                    File.Delete( absolute );
                }
            }
        }

        public static bool ExistsFile( string absolute ) {
            if ( string.IsNullOrEmpty( absolute ) )
                return false;
            return ( File.Exists( absolute ) ? true : false );
        }

        public static string Read( string absolute ) {
            string str;
            if ( File.Exists( absolute ) ) {
                str = File.ReadAllText( absolute, Encoding.UTF8 );
            } else {
                str = null;
            }
            return str;
        }

        public static byte[] ReadAllByte( string absolute ) {
            if ( File.Exists( absolute ) ) {
                return File.ReadAllBytes( absolute );
            }
            return null;
        }

        public static void WriteFile( string data, string absolute ) {
            FileWorker.WriteFile( Encoding.UTF8.GetBytes( data ), absolute );
        }

        public static void WriteFile( byte[] buffer, string absolute ) {
            string directoryName = Path.GetDirectoryName( absolute );
            if ( !Directory.Exists( directoryName ) ) {
                Directory.CreateDirectory( directoryName );
            }
            if ( File.Exists( absolute ) ) {
                File.Move( absolute, string.Concat( absolute, "__old.", Guid.NewGuid( ).ToString( "N" ) ) );
            }
            using ( FileStream fileStream = new FileStream( absolute, FileMode.CreateNew, FileAccess.ReadWrite ) ) {
                try {
                    fileStream.Write( buffer, 0, ( int )buffer.Length );
                    fileStream.Flush( true );
                } finally {
                    GC.Collect( );
                }
            }
        }
    }
}