$(function () {
    $("#ContentPlaceHolder1_843c175b_4364_409c_a87e_d0c9d3be2825").bind("change", CalcDateVacation);
    $("#ContentPlaceHolder1_2d82d0e9_9d87_44a1_be2d_f7b7f801f18d").bind("change", CalcDateVacation);
    $("#ContentPlaceHolder1_08ac94af_62fe_4e85_afef_de34f955fb67").bind("change", CalcDateVacation);
    $("#ContentPlaceHolder1_528c2314_b482_45b9_b83c_1f16b5b1d87f").bind("change", CalcLoan);
    $("#ContentPlaceHolder1_367e19e1_8689_4747_a918_e0bff7dc78e4").bind("change", CalcLoan);
    //$("#ContentPlaceHolder1_27af6c96_6d3f_444a_8fa4_621dbadbb91f").bind("change", CalcDateVacation);
   // nction () {
    $("#ContentPlaceHolder1_025bd03a_4d91_481c_8584_31a56ae044ae").bind("change", CalcDateVacationSales);
    $("#ContentPlaceHolder1_d4a11317_28a6_40ed_8266_39322a4dd6d9").bind("change", CalcDateVacationSales);
    $("#ContentPlaceHolder1_bf7f4ccd_4fa6_4609_b181_cf7d401d8dda").bind("change", CalcDateVacationSales);

    $("#ContentPlaceHolder1_DDLDuration_Day").bind("change", CalcDateEnd);
    $("#ContentPlaceHolder1_txtProject_Start").bind("change", CalcDateEnd);

});

function CalcDateVacation() {
            var Txtstart = $('#ContentPlaceHolder1_81bb1afc_6281_452b_916a_dbb26d11314e').val();
            var Txtend = $('#ContentPlaceHolder1_27af6c96_6d3f_444a_8fa4_621dbadbb91f').val();
            //var start, end;

            if ($('#ContentPlaceHolder1_81bb1afc_6281_452b_916a_dbb26d11314e').val() != '' && $('#ContentPlaceHolder1_27af6c96_6d3f_444a_8fa4_621dbadbb91f').val() != '') {
                var start = new Date(Txtstart.substring(0, 4) , Txtstart.substring(5, 7) , Txtstart.substring(8, 10));
                var end = new Date(Txtend.substring(0, 4) , Txtend.substring(5, 7) , Txtend.substring(8, 10));
//                alert(start)
                //                alert(end)
                var days = new Date(end - start) / (1000 * 60 * 60 * 24);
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
                $('#ContentPlaceHolder1_843c175b_4364_409c_a87e_d0c9d3be2825').val(0);
            }
}
function CalcLoan() {
    var amount = $('#ContentPlaceHolder1_528c2314_b482_45b9_b83c_1f16b5b1d87f').val();
    var installment = $('#ContentPlaceHolder1_88d72d31_bcbe_423b_b506_5a63d87b017b').val();
    var CountInstall = $('#ContentPlaceHolder1_367e19e1_8689_4747_a918_e0bff7dc78e4').val();
    $('#ContentPlaceHolder1_88d72d31_bcbe_423b_b506_5a63d87b017b').val(amount / CountInstall);
}


function CalcDateVacationSales() {
            var Txtstart = $('#ContentPlaceHolder1_6e5efc6c_bab9_49ca_a8f0_5dcdd3e69fe7').val();
            var Txtend = $('#ContentPlaceHolder1_2db6b4f9_32d6_4b52_b4d1_79340d9c0879').val();
            //var start, end;

            if ($('#ContentPlaceHolder1_6e5efc6c_bab9_49ca_a8f0_5dcdd3e69fe7').val() != '' && $('#ContentPlaceHolder1_2db6b4f9_32d6_4b52_b4d1_79340d9c0879').val() != '') {
                var start = new Date(Txtstart.substring(0, 4) , Txtstart.substring(5, 7) , Txtstart.substring(8, 10));
                var end = new Date(Txtend.substring(0, 4) , Txtend.substring(5, 7) , Txtend.substring(8, 10));
//                alert(start)
                //                alert(end)
                var days = new Date(end - start) / (1000 * 60 * 60 * 24);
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
                $('#ContentPlaceHolder1_025bd03a_4d91_481c_8584_31a56ae044ae').val(0);
            }
}

      
function CalcDateEnd() {
    alert('welcome');
    var Txtstart = $('#ContentPlaceHolder1_txtProject_Start').val();
    var Txtend = $('#ContentPlaceHolder1_txtProject_END').val();
    var days = $('#ContentPlaceHolder1_DDLDuration_Day').find(":selected").val();
    //var days = $('select[name=ContentPlaceHolder1_DDLDuration_Day]').val()
    alert(days);
    //var date = new Date($("#ContentPlaceHolder1_txtProject_Start").val());
    var date = new Date(Txtstart.substring(0, 4), Txtstart.substring(5, 7), Txtstart.substring(8, 10));    
    alert(days);
    if (!isNaN(date.getTime())) {
        alert('yes');
        if (days < 30) {
            date.setDate(date.getDate() + parseInt(days));
        }
        else {
            var month = days / 30;
            date.setMonth(date.getMonth() + parseInt(month));
        }
        var dateEnd = date.getFullYear() + '/' + (date.getMonth()) + '/' + date.getDate();
        $("#ContentPlaceHolder1_txtProject_END").val(dateEnd);
    } else {
        alert("Invalid Date");
    }
}
