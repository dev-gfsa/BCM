
function ListOfItem() {  
    var win = window.open("/popup/POPItems.aspx?Item_Type=0&Code=ContentPlaceHolder1_TxtItemCode&Name=ContentPlaceHolder1_TxtItemName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();    
}
function ListOfSupplier() {
    var win = window.open("/popup/POPsupplier.aspx?Code=ContentPlaceHolder1_TxtSupCode&Name=ContentPlaceHolder1_TxtSupName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus(); 
}
function ListOfCustomer() {   
    var win = window.open("/popup/POPCustomers.aspx?Code=ContentPlaceHolder1_TxtCustomerCode&Name=ContentPlaceHolder1_TxtCustomerName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=720,height=580,scrollbars=no");
    win.focus();     
}
function ListOfStudent() {
    var win = window.open("/popup/POPStudent.aspx?Code=ContentPlaceHolder1_TxtStudentCode&Name=ContentPlaceHolder1_TxtStudentName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=620,height=580,scrollbars=no");
    win.focus();
}
function ListOfProject() {
    var win = window.open("/popup/POPProject.aspx?Code=ContentPlaceHolder1_txtProject_Code&Name=ContentPlaceHolder1_txtProject_Name", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=610,height=580,scrollbars=no");
    win.focus(); 
}
function ListOfEmployee() {
    var win = window.open("/popup/POPEmployee.aspx?Code=ContentPlaceHolder1_TxtEmp_ID&Name=ContentPlaceHolder1_TxtEmp_Name", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();     
}
function ListOfAccounts() {
    var win = window.open("/popup/POPAccount.aspx?Code=ContentPlaceHolder1_TxtAccountCode&Name=ContentPlaceHolder1_TxtAccountName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();    
}

function ListOfinvestor() {
    mretdlg = showModalDialog('/Installment/LOV.aspx?Name=INV_NAME&Id=INVESTOR_ID&TableName=INVEST_INVESTOR', "", "font-family:Verdana; font-size:12; dialogWidth:50em; dialogHeight:50em; status:no;resizable:no;center:yes;")
    if (mretdlg != null) {
        var s = mretdlg
        ss = s.split(";")
        document.all("ContentPlaceHolder1_txtinvestorid").value = ss[0]
        document.all("ContentPlaceHolder1_txtinvestorname").value = ss[1]
    }
}
function ListOfsuponser() {
    mretdlg = showModalDialog('/Installment/LOV.aspx?Name=SPO_NAME&Id=SPONSOR_ID&TableName=INVEST_SPONSOR', "", "font-family:Verdana; font-size:12; dialogWidth:50em; dialogHeight:50em; status:no;resizable:no;center:yes;")
    if (mretdlg != null) {
        var s = mretdlg
        ss = s.split(";")
        document.all("ContentPlaceHolder1_txtsuponserid").value = ss[0]
        document.all("ContentPlaceHolder1_txtsuponsername").value = ss[1]
    }
}
function ListOFACTION() {
    mretdlg = showModalDialog('/Installment/LOVACTION.aspx', "", "font-family:Verdana; font-size:12; dialogWidth:50em; dialogHeight:50em; status:no;resizable:no;center:yes;")
    if (mretdlg != null) {
        var s = mretdlg
        ss = s.split(";")
        document.all("ContentPlaceHolder1_txtactionid").value = ss[0]
        __doPostBack('txtactionid_TextChanged', '');
    }
}
function ListOfCustomerInvestor() {
    mretdlg = showModalDialog('/Installment/INVEST_LOV.aspx', "", "font-family:Verdana; font-size:12; dialogWidth:50em; dialogHeight:50em; status:no;resizable:no;center:yes;")
    if (mretdlg != null) {
        var s = mretdlg
        ss = s.split(";")
        document.all("ContentPlaceHolder1_txtcustomerid").value = ss[0]
        document.all("ContentPlaceHolder1_txtcustomername").value = ss[1]
    }
}

function ListOfEmployee2() {
    var win = window.open("/popup/POPEmployee.aspx?Code=ContentPlaceHolder1_TxtEmp_ID2&Name=ContentPlaceHolder1_TxtEmp_Name2", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();     

    //mretdlg = showModalDialog('/Apps/HR/LOV.aspx', "", "font-family:Verdana; font-size:12; dialogWidth:50em; dialogHeight:50em; status:no;resizable:no;center:yes;")
    //if (mretdlg != null) {
    //    var s = mretdlg
    //    ss = s.split(";")
    //    document.all("ContentPlaceHolder1_TxtEmp2_ID").value = ss[0]
    //    document.all("ContentPlaceHolder1_TxtEmp2_Name").value = ss[1]
    //}
}
function ListOfItem2() {
    var win = window.open("/popup/POPItems2.aspx?Code=ContentPlaceHolder1_TxtItemCode2&Name=ContentPlaceHolder1_TxtItemName2", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();   
}
function ListOfCandidate() {

    var win = window.open("/popup/POPCandidate.aspx?Item_Type=1&Code=ContentPlaceHolder1_txtCandidate_ID&Name=ContentPlaceHolder1_txtCandidate_Name", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();    
    
}
function ListOfContractEQU() {
    mretdlg = showModalDialog('/popup/POPContractEQU.aspx', "", "font-family:Verdana; font-size:12; dialogWidth:50em; dialogHeight:50em; status:no;resizable:no;center:yes;")
    if (mretdlg != null) {
        var s = mretdlg
        ss = s.split(";")
        document.all("ContentPlaceHolder1_TxtContract_Code").value = ss[0]
        __doPostBack("ContentPlaceHolder1_TxtContract_Code", "TextChanged");
    }
}
function ListOfRealEstate() {
    var win = window.open("/popup/POPReal_Estate.aspx?Code=TxtRealEstate_Code&Name=TxtRealEstate_Name", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=750,height=580,scrollbars=no");
    win.focus();    
}
//function ListOfPM_Item() {  
//    var Code = document.getElementById("ContentPlaceHolder1_txtProject_Code").value;
//    var win = window.open("/popup/POP_PM_Items2.aspx?Code=ContentPlaceHolder1_TxtItemCode&Name=ContentPlaceHolder1_TxtItemName&ValueCode=" + Code, null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
//    win.focus();    
//}
function ListOfAssetEQU() {
    var win = window.open("/popup/POPAssets.aspx?Code=ContentPlaceHolder1_TxtAsset_ID&Name=ContentPlaceHolder1_TxtAsset_Name", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();      
}
function ListOfServices() {
    var win = window.open("/popup/POPServices.aspx?Code=ContentPlaceHolder1_txtProject_Code&Name=ContentPlaceHolder1_txtProject_Name", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();
}
function ListOfServices_Customer() {
    var win = window.open("/popup/POPServices_Customer.aspx?Customer_Code=ContentPlaceHolder1_TxtCustomerCode&Customer_name=ContentPlaceHolder1_TxtCustomerName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();
}
function ListOfMembers() {
    var win = window.open("/popup/POPMembers.aspx?Code=ContentPlaceHolder1_TxtMemberCode&Name=ContentPlaceHolder1_TxtMemberName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();
}
function ListOfItem_Price_Groups(ItemCode) {
    var win = window.open("/popup/POPItem_Price_Groups.aspx?Code=" + ItemCode + "&Name=ContentPlaceHolder1_TxtMemberName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();
}
function OpenScane(ID) {
    var win = window.open("/Scanning/online_scan.aspx?ID=" + ID, null, "height=800,width=980,status=yes,toolbar=no,menubar=no,location=no,scrollbars=yes,resizable=yes");
    win.focus();
}
function ListOfSubContarct() {
    var win = window.open("/popup/POPSubContarct.aspx?Code=ContentPlaceHolder1_txtProject_Code&Name=ContentPlaceHolder1_txtProject_Name", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=610,height=580,scrollbars=no");
    win.focus();
}
function ListOfCustomer7() {
    var win = window.open("/popup/POPCustomers7.aspx?Code=ContentPlaceHolder1_TxtCustomerCode&Name=ContentPlaceHolder1_TxtCustomerName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();
}
function ListOfProject3() {
    var win = window.open("/popup/POPProject2.aspx?Code=ContentPlaceHolder1_txtProject_Code&Name=ContentPlaceHolder1_txtProject_Name", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=610,height=580,scrollbars=no");
    win.focus();
}
function ListOfMembers() {
    var win = window.open("/popup/POPMembers.aspx?Code=ContentPlaceHolder1_TxtMemberCode&Name=ContentPlaceHolder1_TxtMemberName", null, "toolbar=no,location=no,titlebar=no,status=no,menubar=no,scrollbars=no,resizable=no,width=520,height=580,scrollbars=no");
    win.focus();
}