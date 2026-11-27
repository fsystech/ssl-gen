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
// 4:13 PM 6/17/2021
// Rajib Chy
using System.Collections.Generic;
namespace FSys.Framework;
public static class DictionaryExt {
    public static TValue TryGetValue<TKey, TValue>(
        this Dictionary<TKey, TValue> self, TKey key
    ) {
        if ( self.TryGetValue( key, out TValue value ) ) {
            return value;
        }
        return default;
    }
    public static string TryGetString<TKey, TValue>(
        this Dictionary<TKey, TValue> self, TKey key
    ) {
        if ( self.TryGetValue( key, out TValue value ) ) {
            return value.ToString( );
        }
        return string.Empty;
    }
    public static int TryGetInt<TKey, TValue>(
        this Dictionary<TKey, TValue> self, TKey key, int defaultValue = -1
    ) {
        int result = defaultValue;
        if ( !self.TryGetValue( key, out TValue value ) ) return result;
        if ( value == null ) return result;
        if ( !int.TryParse( value.ToString( ), out result ) ) return result;
        return result;
    }
    public static decimal TryGetDecimal<TKey, TValue>(
       this Dictionary<TKey, TValue> self, TKey key, decimal defaultValue = -1
   ) {
        decimal result = defaultValue;
        if ( !self.TryGetValue( key, out TValue value ) ) return result;
        if ( value == null ) return result;
        if ( !decimal.TryParse( value.ToString( ), out result ) ) return result;
        return result;
    }
    public static long TryGetLong<TKey, TValue>(
        this Dictionary<TKey, TValue> self, TKey key, long defaultValue = -1
    ) {
        long result = defaultValue;
        if ( !self.TryGetValue( key, out TValue value ) ) return result;
        if ( !long.TryParse( value.ToString( ), out result ) ) return result;
        return result;
    }
    public static bool TryGetBool<TKey, TValue>(
        this Dictionary<TKey, TValue> self, TKey key, bool defaultValue = false
    ) {
        bool result = defaultValue;
        if ( !self.TryGetValue( key, out TValue value ) ) return result;
        if ( value == null ) return result;
        if ( !bool.TryParse( value.ToString( ), out result ) ) return result;
        return result;
    }
}