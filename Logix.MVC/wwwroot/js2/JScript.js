
function Mid(str, start, len) {
    if (start < 0 || len < 0) return "";
    var iEnd, iLen = String(str).length;
    if (start + len > iLen)
        iEnd = iLen;
    else
        iEnd = start + len;
    return String(str).substring(start, iEnd);
}
function Left(str, n) {
    if (n <= 0)
        return "";
    else if (n > String(str).length)
        return str;
    else
        return String(str).substring(0, n);
}

function SHorof(X) {
    var Letter1;
    var Letter2;
    var Letter3;
    var Letter4;
    var Letter5;
    var Letter6;
    var newarray = new Array("0", "00", "000", "0000", "00000", "000000", "0000000", "00000000", "000000000", "0000000000", "00000000000", "000000000000");
    var C;
    //  var n  = parseInt(X);
    //    return X
    if (X.length < 12) {
        // return newarray[12 - X.length]
        C = newarray[12 - X.length] + X;
        //return (C)
    }

    else {

        C = X;
        //return (C)
    }


    var C1 = Mid(C, 12, 1);

    switch (parseInt(C1)) {
        case 1:
            Letter1 = "واحد";
            break;
        case 2:
            Letter1 = "اثنان";
            break;
        case 3:
            Letter1 = "ثلاثة";
            break;
        case 4:
            Letter1 = "اربعة";
            break;
        case 5:
            Letter1 = "خمسة";
            break;
        case 6:
            Letter1 = "ستة";
            break;
        case 7:
            Letter1 = "سبعة";
            break;
        case 8:
            Letter1 = "ثمانية";
            break;
        case 9:
            Letter1 = "تسعة";
            break;
        default: Letter1 = "";
    }
    //return Letter1;
    var C2 = Mid(C, 11, 1)
    switch (parseInt(C2)) {
        case 1: Letter2 = "عشر"; break;
        case 2: Letter2 = "عشرون"; break;
        case 3: Letter2 = "ثلاثون"; break;
        case 4: Letter2 = "اربعون"; break;
        case 5: Letter2 = "خمسون"; break;
        case 6: Letter2 = "ستون"; break;
        case 7: Letter2 = "سبعون"; break;
        case 8: Letter2 = "ثمانون"; break;
        case 9: Letter2 = "تسعون"; break;
        default: Letter2 = "";
    }
    //return Letter2;
    if ((Letter1 != "") && (C2 > 1)) {
        Letter2 = Letter1 + " و" + Letter2;
    }
    if (Letter2 == "") {
        Letter2 = Letter1;
    }
    if (C1 == 0 && C2 == 1) {
        Letter2 = Letter2 + "ة";
    }
    if (C1 == 1 && C2 == 1) {
        Letter2 = "احدى عشر";
    }
    if (C1 == 2 && C2 == 1) {
        Letter2 = "اثنى عشر";
    }
    if (C1 > 2 && C2 == 1) {
        Letter2 = Letter1 + " " + Letter2;
    }
    var C3 = Mid(C, 10, 1);
    // return C3
    if (parseInt(C3) == 1)
        Letter3 = "مائة";
    else if (parseInt(C3) == 2)
        Letter3 = "مئتان";
    else if (parseInt(C3) > 2)
        Letter3 = Left(SHorof(C3), SHorof(C3).length - 1) + "مائة";
    else
        Letter3 = "";

    if (Letter3 != "" && Letter2 != "") {
        Letter3 = Letter3 + " و" + Letter2;
    }
    if (Letter3 == "") {
        Letter3 = Letter2
    }


    var C4 = Mid(C, 7, 3)
    if (parseInt(C4) == 1)
        Letter4 = "الف";
    else if (parseInt(C4) == 2)
        Letter4 = "الفان";
    else if (parseInt(C4) >= 3 && parseInt(C4) < 10)
        Letter4 = SHorof(C4) + " آلاف";
    else if (parseInt(C4) >= 10)
        Letter4 = SHorof(C4) + " الف";
    else
        Letter4 = "";


    if ((Letter4 != "") && (Letter3 != "")) {
        Letter4 = Letter4 + " و" + Letter3;
    }
    if (Letter4 == "") {
        Letter4 = Letter3
    }
    var C5 = Mid(C, 4, 3)


    if (parseInt(C5) == 1)
        Letter5 = "مليون";
    else if (parseInt(C5) == 2)
        Letter5 = "مليونان";
    else if (parseInt(C5) >= 3 && parseInt(C5) < 10)
        Letter5 = SHorof(C5) + " ملايين";
    else if (parseInt(C5) > 10)
        Letter5 = SHorof(C5) + " مليون";
    else
        Letter5 = "";

    if ((Letter5 != "") && (Letter4 != "")) {
        Letter5 = Letter5 + " و" + Letter4
    }
    if (Letter5 == "") {
        Letter5 = Letter4
    }
    var C6 = Mid(C, 1, 3)
    if (parseInt(C6) == 1)
        Letter6 = "مليار";
    else if (parseInt(C6) == 2)
        Letter6 = "ملياران";
    else if (parseInt(C6) >= 2)
        Letter6 = SHorof(C6) + " مليار";
    else
        Letter6 = "";

    if ((Letter6 != "") && (Letter5 != "")) {
        Letter6 = Letter6 + " و" + Letter5
    }
    if (Letter6 == "") {
        Letter6 = Letter5
    }
    return Letter6
}

String.prototype.capitalize = function () {
    return this.replace(/(?:^|\s)\S/g, function (a) { return a.toUpperCase(); });
};


   
        
        function horof(idvalue, typeofitem, hal, coid) {
            var X = idvalue;
        var result;
        var Ma = ' ' + typeofitem
        var Mi = ' ' + hal
        var n = parseInt(X);
        var B = X.indexOf(".");
        var Dval = X.split(".");
            if (Dval.length > 1) {                 
                var riyalHorof = lang == "1" ? SHorof(Dval[0]) : numberToWords.toWords(Dval[0]).capitalize() ;
        var halalaHorof = lang == "1" ? SHorof(Dval[1]) : numberToWords.toWords(Dval[1]).capitalize() ;

                if (riyalHorof != "" && halalaHorof != "") {
            document.getElementById(coid).value = riyalHorof + Ma + " " + and + " " + halalaHorof + Mi;
        }

                if (riyalHorof != "" && halalaHorof == "") {
            document.getElementById(coid).value = riyalHorof + Ma;
        }

                if (riyalHorof == "" && halalaHorof != "") {
            document.getElementById(coid).value = halalaHorof + Mi;
        }

                if (riyalHorof == "" && halalaHorof == "") {
            document.getElementById(coid).value = "";
        }
            }  else {               
                var riyalHorof = lang == "1" ? SHorof(Dval[0]) : numberToWords.toWords(Dval[0]).capitalize();

                if (riyalHorof == "") {
            document.getElementById(coid).value = "";
        } else {
            document.getElementById(coid).value = riyalHorof + Ma;
        }
    }
}
function GetCurrency() {
    var Currency_ID
    var riyal
    var DDlCurrency = document.getElementById('ContentPlaceHolder1_DDlCurrency');
    Currency_ID = DDlCurrency.options[DDlCurrency.selectedIndex].value;

    $.ajax({
        type: 'post',
        contentType: "application/json; charset=utf-8",
        url: '/Apps/Accounting/GL/Get_Acc_Type.asmx/Get_Currency',
        data: "{'Currency_ID':'" + Currency_ID + "'}",
        async: false,
        success: function (data) {
            riyal = data.d;
        },
        error: function (err) {
            alert(err);
        }
    });
    return riyal
}

function GetCurrencySubUnit() {
    var Currency_ID
    var halala
    var DDlCurrency = document.getElementById('ContentPlaceHolder1_DDlCurrency');
    Currency_ID = DDlCurrency.options[DDlCurrency.selectedIndex].value;

    $.ajax({
        type: 'post',
        contentType: "application/json; charset=utf-8",
        url: '/Apps/Accounting/GL/Get_Acc_Type.asmx/Get_CurrencySubUnit',
        data: "{'Currency_ID':'" + Currency_ID + "'}",
        async: false,
        success: function (data) {
            halala = data.d;
        },
        error: function (err) {
            alert(err);
        }
    });
    return halala
}
    