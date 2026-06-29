$(function () {
    //$("#ContentPlaceHolder1_TxtDuration").bind("change", CalcDateEndPO);
    $("#ContentPlaceHolder1_843c175b_4364_409c_a87e_d0c9d3be2825").bind("change", CalcDateVacation);
    $("#ContentPlaceHolder1_2d82d0e9_9d87_44a1_be2d_f7b7f801f18d").bind("change", CalcDateVacation);
    $("#ContentPlaceHolder1_08ac94af_62fe_4e85_afef_de34f955fb67").bind("change", CalcDateVacation);
    $("#ContentPlaceHolder1_8c9db910_93fb_4a52_9ad4_96823442c0e1").bind("change", CalcDateVacation);
    $("#ContentPlaceHolder1_528c2314_b482_45b9_b83c_1f16b5b1d87f").bind("change", CalcLoan);
    $("#ContentPlaceHolder1_367e19e1_8689_4747_a918_e0bff7dc78e4").bind("change", CalcLoan);
    
    //$("#ContentPlaceHolder1_27af6c96_6d3f_444a_8fa4_621dbadbb91f").bind("change", CalcDateVacation);
   // nction () {
    $("#ContentPlaceHolder1_025bd03a_4d91_481c_8584_31a56ae044ae").bind("change", CalcDateVacationSales);
    $("#ContentPlaceHolder1_d4a11317_28a6_40ed_8266_39322a4dd6d9").bind("change", CalcDateVacationSales);
    $("#ContentPlaceHolder1_bf7f4ccd_4fa6_4609_b181_cf7d401d8dda").bind("change", CalcDateVacationSales);
    $("#ContentPlaceHolder1_3cc6b92a_5852_49d0_b5b0_596b882e7a37").bind("change", CalcDateVacationSales);


    $("#ContentPlaceHolder1_c5dead69_bfe7_4778_a34c_dfb74a800904").bind("change", CalcDateMandate);
    $("#ContentPlaceHolder1_f56358dc_f499_4bbf_b8b9_9938b0673f26").bind("change", CalcDateMandate);
    $("#ContentPlaceHolder1_610f49bd_09ec_42b5_b6db_221db65b22ff").bind("change", CalcDateMandate);

    $("#ContentPlaceHolder1_TxtVacation_SDate").bind("change", CalcDateVacationHR);
    $("#ContentPlaceHolder1_TxtVacation_EDate").bind("change", CalcDateVacationHR);
    //$("#ContentPlaceHolder1_TxtVacation_Account_Day").bind("change", CalcDateVacationHR);
    
    $("#ContentPlaceHolder1_DDLDuration_Day").bind("change", CalcDateEnd);
    $("#ContentPlaceHolder1_txtProject_Start").bind("change", CalcDateEnd);  

});
function parseDate(str) {
    var mdy = str.split('/');
    return new Date(mdy[2], mdy[0] - 1, mdy[1]);
}
function datediff(first, second) {
    // Take the difference between the dates and divide by milliseconds per day.
    // Round to nearest whole number to deal with DST.
    return Math.round((second - first) / (1000 * 60 * 60 * 24)) +1 ;
}
function CalcDateVacation() {
    var DDLVacType = document.getElementById("ContentPlaceHolder1_8c9db910_93fb_4a52_9ad4_96823442c0e1");

    var VacType = DDLVacType.options[DDLVacType.selectedIndex].value;

            var Txtstart = $('#ContentPlaceHolder1_81bb1afc_6281_452b_916a_dbb26d11314e').val();
            var Txtend = $('#ContentPlaceHolder1_27af6c96_6d3f_444a_8fa4_621dbadbb91f').val();
            //var start, end;
            var SyearG, SmonthG, SDayG
            SyearG = Txtstart.substring(0, 4);
            SmonthG = Txtstart.substring(5, 7);
            SDayG = Txtstart.substring(8, 10);

            var EyearG, EmonthG, EDayG
            EyearG = Txtend.substring(0, 4);
            EmonthG = Txtend.substring(5, 7);
            EDayG = Txtend.substring(8, 10);
            var SDate, EDate
            SDate = SmonthG + '/' + SDayG + '/' + SyearG ;
            EDate = EmonthG + '/' + EDayG + '/' + EyearG;
            

            var start = new Date(Txtstart.substring(0, 4), Txtstart.substring(5, 7), Txtstart.substring(8, 10));
            var end = new Date(Txtend.substring(0, 4), Txtend.substring(5, 7), Txtend.substring(8, 10));

            var days
            //if (Txtstart.substring(5, 7) != Txtend.substring(5, 7)) {

            //    days = new Date(end - start) / (1000 * 60 * 60 * 24) + 2
            //}
            //else {
            //    days = new Date(end - start) / (1000 * 60 * 60 * 24) + 1
            //}
            days=datediff(parseDate(SDate), parseDate(EDate));
            if ($('#ContentPlaceHolder1_81bb1afc_6281_452b_916a_dbb26d11314e').val() != '' && $('#ContentPlaceHolder1_27af6c96_6d3f_444a_8fa4_621dbadbb91f').val() != '' && VacType == 1){
                
                $('#ContentPlaceHolder1_843c175b_4364_409c_a87e_d0c9d3be2825').val(days);
                var balance = $('#ContentPlaceHolder1_e1910259_1d19_4a80_b538_a46b3d98bf60').val();
                if (balance < days) {
                    $('#ContentPlaceHolder1_2d82d0e9_9d87_44a1_be2d_f7b7f801f18d').val(balance)
                    $('#ContentPlaceHolder1_08ac94af_62fe_4e85_afef_de34f955fb67').val(days - balance)
                }
                else {
                    $('#ContentPlaceHolder1_2d82d0e9_9d87_44a1_be2d_f7b7f801f18d').val(days)
                    $('#ContentPlaceHolder1_08ac94af_62fe_4e85_afef_de34f955fb67').val(0)
                }

            } else {
                $('#ContentPlaceHolder1_843c175b_4364_409c_a87e_d0c9d3be2825').val(days);
                $('#ContentPlaceHolder1_2d82d0e9_9d87_44a1_be2d_f7b7f801f18d').val(0)
                $('#ContentPlaceHolder1_08ac94af_62fe_4e85_afef_de34f955fb67').val(0)
            }
}
function CalcLoan() {
    var amount = $('#ContentPlaceHolder1_528c2314_b482_45b9_b83c_1f16b5b1d87f').val();
    var installment = $('#ContentPlaceHolder1_88d72d31_bcbe_423b_b506_5a63d87b017b').val();
    var CountInstall = $('#ContentPlaceHolder1_367e19e1_8689_4747_a918_e0bff7dc78e4').val();
    $('#ContentPlaceHolder1_88d72d31_bcbe_423b_b506_5a63d87b017b').val(amount / CountInstall);
}



    function CalcDateVacationSales()
 {
    var DDLVacType = document.getElementById("ContentPlaceHolder1_3cc6b92a_5852_49d0_b5b0_596b882e7a37");

    var VacType = DDLVacType.options[DDLVacType.selectedIndex].value;
            var Txtstart = $('#ContentPlaceHolder1_6e5efc6c_bab9_49ca_a8f0_5dcdd3e69fe7').val();
            var Txtend = $('#ContentPlaceHolder1_2db6b4f9_32d6_4b52_b4d1_79340d9c0879').val();
            //var start, end;
            var start = new Date(Txtstart.substring(0, 4), Txtstart.substring(5, 7), Txtstart.substring(8, 10));
            var end = new Date(Txtend.substring(0, 4), Txtend.substring(5, 7), Txtend.substring(8, 10));
            var days = new Date(end - start) / (1000 * 60 * 60 * 24) + 1;
            if ($('#ContentPlaceHolder1_6e5efc6c_bab9_49ca_a8f0_5dcdd3e69fe7').val() != '' && $('#ContentPlaceHolder1_2db6b4f9_32d6_4b52_b4d1_79340d9c0879').val() != '' && VacType == 1) {
                
//                alert(start)
                //                alert(end)
                
                $('#ContentPlaceHolder1_025bd03a_4d91_481c_8584_31a56ae044ae').val(days);
                var balance = $('#ContentPlaceHolder1_c4933940_14fa_4abf_887e_750521cbb851').val();
                if (balance < days) {
                    $('#ContentPlaceHolder1_d4a11317_28a6_40ed_8266_39322a4dd6d9').val(balance)
                    $('#ContentPlaceHolder1_bf7f4ccd_4fa6_4609_b181_cf7d401d8dda').val(days - balance)
                }
                else {
                    $('#ContentPlaceHolder1_d4a11317_28a6_40ed_8266_39322a4dd6d9').val(days)
                    $('#ContentPlaceHolder1_bf7f4ccd_4fa6_4609_b181_cf7d401d8dda').val(0)
                }

            } else {
                $('#ContentPlaceHolder1_025bd03a_4d91_481c_8584_31a56ae044ae').val(days);
                $('#ContentPlaceHolder1_d4a11317_28a6_40ed_8266_39322a4dd6d9').val(0);
                $('#ContentPlaceHolder1_bf7f4ccd_4fa6_4609_b181_cf7d401d8dda').val(0)                
            }
        }

        function CalcDateMandate() {

            var Txtstart = $('#ContentPlaceHolder1_c5dead69_bfe7_4778_a34c_dfb74a800904').val();
            var Txtend = $('#ContentPlaceHolder1_f56358dc_f499_4bbf_b8b9_9938b0673f26').val();
            //var start, end;
            var start = new Date(Txtstart.substring(0, 4), Txtstart.substring(5, 7), Txtstart.substring(8, 10));
            var end = new Date(Txtend.substring(0, 4), Txtend.substring(5, 7), Txtend.substring(8, 10));
            var days = new Date(end - start) / (1000 * 60 * 60 * 24) ;
            if ($('#ContentPlaceHolder1_c5dead69_bfe7_4778_a34c_dfb74a800904').val() != '' && $('#ContentPlaceHolder1_f56358dc_f499_4bbf_b8b9_9938b0673f26').val() != '') {

                //                alert(start)
                //                alert(end)

                $('#ContentPlaceHolder1_610f49bd_09ec_42b5_b6db_221db65b22ff').val(days);
                

            } else {
                $('#ContentPlaceHolder1_610f49bd_09ec_42b5_b6db_221db65b22ff').val(0);
                
            }
        }

        function CalcDateVacationHR() {

            var Txtstart = $('#ContentPlaceHolder1_TxtVacation_SDate').val();
            var Txtend = $('#ContentPlaceHolder1_TxtVacation_EDate').val();
            //var start, end;
            var SyearG, SmonthG, SDayG
            SyearG = Txtstart.substring(0, 4);
            SmonthG = Txtstart.substring(5, 7);
            SDayG = Txtstart.substring(8, 10);

            var EyearG, EmonthG, EDayG
            EyearG = Txtend.substring(0, 4);
            EmonthG = Txtend.substring(5, 7);
            EDayG = Txtend.substring(8, 10);
            var SDate, EDate
            SDate = SmonthG + '/' + SDayG + '/' + SyearG;
            EDate = EmonthG + '/' + EDayG + '/' + EyearG;
            var days            
            days = datediff(parseDate(SDate), parseDate(EDate));
            if ($('#ContentPlaceHolder1_TxtVacation_SDate').val() != '' && $('#ContentPlaceHolder1_TxtVacation_EDate').val() != '') {

                //                alert(start)
                //                alert(end)

                $('#ContentPlaceHolder1_TxtVacation_Account_Day').val(days);


            } else {
                $('#ContentPlaceHolder1_TxtVacation_Account_Day').val(0);

            }
        }

        function CalcDateEnd() {
           
            var Txtstart = $('#ContentPlaceHolder1_txtProject_Start').val();
            var Txtend = $('#ContentPlaceHolder1_txtProject_END').val();
            var days = $('#ContentPlaceHolder1_DDLDuration_Day').find(":selected").val();
            //var days = $('select[name=ContentPlaceHolder1_DDLDuration_Day]').val()
           
            //var date = new Date($("#ContentPlaceHolder1_txtProject_Start").val());
            var date = new Date(Txtstart.substring(0, 4), Txtstart.substring(5, 7), Txtstart.substring(8, 10));
           
            if (!isNaN(date.getTime())) {
                
                if (days < 30) {
                    date.setDate(date.getDate() + parseInt(days));
                }
                else {
                    var month = days / 30;
                    date.setMonth(date.getMonth() + parseInt(month));
                }
                var iLen = String('0' + (date.getDate())).length;
                var dateEnd = date.getFullYear() + '/' + String('0' + (date.getMonth())).substring(0, 2) + '/' + String('0' + (date.getDate())).substring(iLen, iLen - 2);
                $("#ContentPlaceHolder1_txtProject_END").val(dateEnd);
            } else {
                alert("Invalid Date");
            }
        }

function CalcDateEndPO() {

    var Txtstart = $('#ContentPlaceHolder1_TxtStartDate').val();
    var Txtend = $('#ContentPlaceHolder1_TxtEndDate').val();

    var days = $('#ContentPlaceHolder1_TxtDuration').val();

  

    var date = new Date(Txtstart.substring(0, 4), Txtstart.substring(5, 7), Txtstart.substring(8, 10));

    if (!isNaN(date.getTime())) {

        if (days < 30) {
            date.setDate(date.getDate() + parseInt(days));
        }
        else {
            var month = days / 30;
            date.setMonth(date.getMonth() + parseInt(month));
        }
        var iLen = String('0' + (date.getDate())).length;
        var dateEnd = date.getFullYear() + '/' + String('0' + (date.getMonth())).substring(0, 2) + '/' + String('0' + (date.getDate())).substring(iLen, iLen - 2);
        $("#ContentPlaceHolder1_TxtEndDate").val(dateEnd);
    } else {
        alert("Invalid Date");
    }
        }    

function get_80_Vest() {
    if ($('#ContentPlaceHolder1_cf46ee82_ad8e_46e6_9d3b_09e3bf93bec5').val() != '' && $('#ContentPlaceHolder1_cf46ee82_ad8e_46e6_9d3b_09e3bf93bec5').val() != '') {


        var Total = $('#ContentPlaceHolder1_cf46ee82_ad8e_46e6_9d3b_09e3bf93bec5').val();
        //var balance = $('#ContentPlaceHolder1_e62b6f43_70c2_4b9b_99cf_d1fa69cbc24a').val(Total*0.8);
        alert(5);
        $('#ContentPlaceHolder1_e62b6f43_70c2_4b9b_99cf_d1fa69cbc24a').val(Total * 0.8);

    }
}
function CalcDateMandateScreen() {

    var Txtstart = $('#ContentPlaceHolder1_TxtFrom_Date').val();
    var Txtend = $('#ContentPlaceHolder1_TxtTo_Date').val();
    //var start, end;
    var start = new Date(Txtstart.substring(0, 4), Txtstart.substring(5, 7), Txtstart.substring(8, 10));
    var end = new Date(Txtend.substring(0, 4), Txtend.substring(5, 7), Txtend.substring(8, 10));
    var days = new Date(end - start) / (1000 * 60 * 60 * 24);
    if ($('#ContentPlaceHolder1_TxtFrom_Date').val() != '' && $('#ContentPlaceHolder1_TxtTo_Date').val() != '') {

        //                alert(start)
        //                alert(end)

        $('#ContentPlaceHolder1_TxtNo_of_night').val(days + 1);


    } else {
        $('#ContentPlaceHolder1_TxtNo_of_night').val(0);

    }
}
$(function () {
    //بيانات الموظف 
    $("#ContentPlaceHolder1_TxtEmpName").bind("change", move);
    $("#ContentPlaceHolder1_TxtID_No").bind("change", move);
    $("#ContentPlaceHolder1_DrpNationality").bind("change", move);
    //البيانات الاساسية
    $("#ContentPlaceHolder1_DrpMarital").bind("change", move);
    $("#ContentPlaceHolder1_DrpGender").bind("change", move);
    $("#ContentPlaceHolder1_txtVisa_No").bind("change", move);
    $("#ContentPlaceHolder1_TxtPassport_No").bind("change", move);
    $("#ContentPlaceHolder1_txtEntry_No").bind("change", move);
    var dateOfBirth = $("#ContentPlaceHolder1_TxtDOB");
    dateOfBirth.calendarsPicker({
        onSelect: function () {
            move();
        }, dateFormat: 'yyyy/mm/dd'
    }, { calendar: $.calendars.instance('Gregorian') });
    //بيانات الاتصال
    $("#ContentPlaceHolder1_TxtOffice_Phone").bind("change", move);
    $("#ContentPlaceHolder1_TxtMobile").bind("change", move);
    // بيانات الوظيفة 
    $("#ContentPlaceHolder1_DrpBranch").bind("change", move);
    $("#ContentPlaceHolder1_DDLLocation").bind("change", move);
    $("#ContentPlaceHolder1_DrpjobCat").bind("change", move);
    $("#ContentPlaceHolder1_DrpQualification_ID").bind("change", move);
    $("#ContentPlaceHolder1_DrpSpecialization_ID").bind("change", move);
    $("#ContentPlaceHolder1_DrpDepartment").bind("change", move);
    // بيانات الراتب 
    $("#ContentPlaceHolder1_DrpContract_Type_ID").bind("change", move);
    $("#ContentPlaceHolder1_TxtSalary").bind("change", move);
    $("#ContentPlaceHolder1_DRPBank_ID").bind("change", move);
    $("#ContentPlaceHolder1_TxtAccount_No").bind("change", move);
    $("#ContentPlaceHolder1_TxtIBAN").bind("change", move);
    $("#ContentPlaceHolder1_TxtDaily_Working_hours").bind("change", move);
    $("#ContentPlaceHolder1_TXtVacation_Days_Year").bind("change", move);
    // الربط مع الحسابات 
    $("#ContentPlaceHolder1_DDLSalary_Group_ID").bind("change", move);
    $("#ContentPlaceHolder1_DDLFacility_ID").bind("change", move);
    // بيانات العقد        
    $("#ContentPlaceHolder1_DDLTrial_Status_ID").bind("change", move);
    var dateOfBirth = $("#ContentPlaceHolder1_TxtTrial_Expiry_Date");
    dateOfBirth.calendarsPicker({
        onSelect: function () {
            move();
        }, dateFormat: 'yyyy/mm/dd'
    }, { calendar: $.calendars.instance('Gregorian') });

    var txtContract_Data = $("#ContentPlaceHolder1_txtContract_Data");
    txtContract_Data.calendarsPicker({
        onSelect: function () {
            move();
        }, dateFormat: 'yyyy/mm/dd'
    }, { calendar: $.calendars.instance('Gregorian') });
    // التامينات الاجتماعية 
    $("#ContentPlaceHolder1_txtGosi_No").bind("change", move);
    $("#ContentPlaceHolder1_TxtGosi_Bisc_Salary").bind("change", move);
    $("#ContentPlaceHolder1_TxtGosi_House_Allowance").bind("change", move);
    $("#ContentPlaceHolder1_TxtGosi_Allowance_Commission").bind("change", move);
    $("#ContentPlaceHolder1_txtGosi_Salary").bind("change", move);
    $("#ContentPlaceHolder1_TxtGosi_Other_Allowances").bind("change", move);
    $("#ContentPlaceHolder1_TxtWork_No").bind("change", move);
    $("#ContentPlaceHolder1_TxtGosi_Rate_Facility").bind("change", move);
    $("#ContentPlaceHolder1_DDlGosi_Type").bind("change", move);

    var txtGosi_Date = $("#ContentPlaceHolder1_txtGosi_Date");
    txtGosi_Date.calendarsPicker({
        onSelect: function () {
            move();
        }, dateFormat: 'yyyy/mm/dd'
    }, { calendar: $.calendars.instance('Gregorian') });

    var txtGois_Subscription_Expiry_Date = $("#ContentPlaceHolder1_txtGois_Subscription_Expiry_Date");
    txtGois_Subscription_Expiry_Date.calendarsPicker({
        onSelect: function () {
            move();
        }, dateFormat: 'yyyy/mm/dd'
    }, { calendar: $.calendars.instance('Gregorian') });







    // التامين الطبي 
    $("#ContentPlaceHolder1_DDLInsurance_Category").bind("change", move);
    $("#ContentPlaceHolder1_DDLInsurance_Company").bind("change", move);
    var txtInsurance_Date_Validity = $("#ContentPlaceHolder1_txtInsurance_Date_Validity");
    txtInsurance_Date_Validity.calendarsPicker({
        onSelect: function () {
            move();
        }, dateFormat: 'yyyy/mm/dd'
    }, { calendar: $.calendars.instance('Gregorian') });

    // التحظير
    $("#ContentPlaceHolder1_DDLAttendance_Type").bind("change", move);



    //$("#ContentPlaceHolder1_243a7081_44bd_4636_8344_344d5c7e064f").bind("change", CalcDateMandatewadimakah_2);
    //$("#ContentPlaceHolder1_b1136417_1c8a_462b_8f27_23c9bbca8510").bind("change", CalcDateMandatewadimakah_3);
    //$("#ContentPlaceHolder1_b1136417_1c8a_462b_8f27_23c9bbca8510").bind("change", CalcAmountMandate_1);



    //var Issuer_Date = $("#ContentPlaceHolder1_TxtID_Issuer_Date");


    //Issuer_Date.calendarsPicker(

    //    {
    //    onSelect: function () {
    //        alert('wow');
    //    } , dateFormat: 'yyyy/mm/dd'
    //    }, { calendar: $.calendars.instance('ummalqura') });

});

