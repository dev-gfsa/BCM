function arabicOnly(e) {
    var unicode = e.charCode ? e.charCode : e.keyCode
    if (unicode != 8) { //if the key isn't the backspace key (which we should allow)
        if (unicode != 32) {
            if ((unicode < 0x0600 || unicode > 0x06FF)) //if not a number or arabic
                return false //disable key press
        }
    }
}
//function ChangeUpgradto()
//{
//   // document.getElementById("BasicInformation_DDLUpgrade_Job_ID").selectedIndex = document.getElementById("BasicInformation_DDLCur_Job_ID").options(0).value
//    alert("sdsds");
//}

