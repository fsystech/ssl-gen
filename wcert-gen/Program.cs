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
// 7:50 PM 9/15/2018 update on 2:56 PM 5/21/2022
// Rajib Chy
using System;
using FSys.Framework;
namespace FSys.WCartGen;
using System.Runtime.InteropServices;
class Program {
    static ICartGenerator _wCartGen;
    private static bool ConsoleCtrlCheck( CtrlTypes ctrlType ) {
        if ( _wCartGen == null ) {
            Console.WriteLine( $"Stoping {App.Name}!" );
            Environment.Exit( Environment.ExitCode );
        } else {
            _wCartGen.Stop( );
        }
        return true;
    }
    private static void Exit( ) {
        ConsoleCtrlCheck( CtrlTypes.EVENT_EXIT );
    }
    static void Main( string[] args ) {
        Arguments arguments = ServiceFactory.BuildApp( args );
        if ( App.UserInteractive ) {
            if ( arguments == null ) {
                Exit( );
                return;
            }
            if ( string.IsNullOrEmpty( arguments.Email ) || string.IsNullOrEmpty( arguments.Web ) ) {
                Arguments.PrintHelp( );
                Exit( );
                return;
            }
            if ( Environment.OSVersion.Platform == PlatformID.Unix ) {
                _wCartGen = new Unix( arguments );
            } else {
                if ( !App.IsWindows ) {
                    Console.WriteLine( "Not suported..." );
                    return;
                }
                _wCartGen = new Win( arguments );
                if ( Environment.UserInteractive ) {
                    SetConsoleCtrlHandler( new HandlerRoutine( ConsoleCtrlCheck ), true );
                    Console.WriteLine( "CTRL+C,CTRL+BREAK or suppress the application to exit" );
                }
            }
            if ( !_wCartGen.Start( ) ) return;
            do {
                if ( _wCartGen.Wait( 1000 ) ) break;
            } while ( !_wCartGen.IsCancellationRequested );
            _wCartGen.Stop( );
        }
        return;
    }
    #region unmanaged
    // Declare the SetConsoleCtrlHandler function
    // as external and receiving a delegate.

    [DllImport( "Kernel32" )]
    public static extern bool SetConsoleCtrlHandler( HandlerRoutine Handler, bool Add );

    // A delegate type to be used as the handler routine
    // for SetConsoleCtrlHandler.
    public delegate bool HandlerRoutine( CtrlTypes CtrlType );

    // An enumerated type for the control messages
    // sent to the handler routine.

    public enum CtrlTypes {
        EVENT_EXIT = -1,
        CTRL_C_EVENT = 0,
        CTRL_BREAK_EVENT,
        CTRL_CLOSE_EVENT,
        CTRL_LOGOFF_EVENT = 5,
        CTRL_SHUTDOWN_EVENT
    }

    #endregion
}
