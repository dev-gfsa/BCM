$(function () {      

    $("#ContentPlaceHolder1_DyAttribute_a8460045_3c42_425b_a682_83b77ed8669e").bind("change", CalcVat); //نسبة الضريبة
    $("#ContentPlaceHolder1_DyAttribute_fcad196e_1c92_4373_9cc7_c72114e292c9").bind("change", CalcContarctNet); //قيمة الضريبة
    $("#ContentPlaceHolder1_DyAttribute_98f27cf1_2cbc_4c3a_b899_bf87c2f7f3cf").bind("change", CalcUnv);  //نسبة الجامعة
    $("#ContentPlaceHolder1_DyAttribute_d885e546_abea_4ca2_b2f8_b6ad5439b235").bind("change", CalcContarctNet); //قيمة  الجامعة
    $("#ContentPlaceHolder1_DyAttribute_0f65cb24_c1cb_4613_b017_f950f27a7e55").bind("change", CalcIns); //نسبة المعهد
    $("#ContentPlaceHolder1_DyAttribute_b10ee749_0ce9_4def_8086_0dafb394efb5").bind("change", CalcContarctNet); //قيمة المعهد
    $("#ContentPlaceHolder1_DyAttribute_5a60201c_b37b_4992_9f25_3d60acb63aa0").bind("change", CalcContarctNet);     //صافي المشروع
    $("#ContentPlaceHolder1_txtProject_Value").bind("change", CalcContarctNet);    //قيمة العقد
});

function CalcVat() {   
    var Vatrate, TotalContarct;
    Vatrate = 0;
    TotalContarct = $("#ContentPlaceHolder1_txtProject_Value").val();      //قيمة العقد
    if ($('#ContentPlaceHolder1_DyAttribute_a8460045_3c42_425b_a682_83b77ed8669e').val() !== '') { //نسبة الضريبة
        Vatrate = $('#ContentPlaceHolder1_DyAttribute_a8460045_3c42_425b_a682_83b77ed8669e').val(); //نسبة الضريبة
    }     
    $('#ContentPlaceHolder1_DyAttribute_fcad196e_1c92_4373_9cc7_c72114e292c9').val((TotalContarct - (TotalContarct / (1 + (Vatrate / 100)))).toFixed(2)); //قيمة الضريبة
    CalcContarctNet();
}
function CalcContarctNet() {
    var Vatamount, unAmount, TotalContarct;
    Vatamount = 0;
    unAmount = 0;
    TotalContarct = 0;

    if ($('#ContentPlaceHolder1_txtProject_Value').val() !== '') {  //قيمة العقد
        TotalContarct = $('#ContentPlaceHolder1_txtProject_Value').val(); //قيمة العقد
    }   
    
   
    if ($('#ContentPlaceHolder1_DyAttribute_fcad196e_1c92_4373_9cc7_c72114e292c9').val() !== '') { //قيمة الضريبة
        Vatamount = $('#ContentPlaceHolder1_DyAttribute_fcad196e_1c92_4373_9cc7_c72114e292c9').val(); //قيمة الضريبة
    }   

    if ($('#ContentPlaceHolder1_DyAttribute_d885e546_abea_4ca2_b2f8_b6ad5439b235').val() !== '') { //قيمة الجامعة
        unAmount = $('#ContentPlaceHolder1_DyAttribute_d885e546_abea_4ca2_b2f8_b6ad5439b235').val();//قيمة الجامعة
    }   

   
    $('#ContentPlaceHolder1_DyAttribute_5a60201c_b37b_4992_9f25_3d60acb63aa0').val((TotalContarct - Vatamount - unAmount).toFixed(2)) //صافي المشروع
}
function CalcUnv() {

    var VatAmount, TotalContarct,UnRate,subtotal;
    VatAmount = 0;
    TotalContarct = $("#ContentPlaceHolder1_txtProject_Value").val(); //قيمة العقد
    VatAmount = $("#ContentPlaceHolder1_DyAttribute_fcad196e_1c92_4373_9cc7_c72114e292c9").val(); //قيمة الضريبة
    subtotal = TotalContarct - VatAmount
    if ($('#ContentPlaceHolder1_DyAttribute_98f27cf1_2cbc_4c3a_b899_bf87c2f7f3cf').val() !== '') { //نسبة الجامعة
        UnRate = $('#ContentPlaceHolder1_DyAttribute_98f27cf1_2cbc_4c3a_b899_bf87c2f7f3cf').val(); //نسبة الجامعة
    }   
    $('#ContentPlaceHolder1_DyAttribute_d885e546_abea_4ca2_b2f8_b6ad5439b235').val((subtotal - (subtotal / (1 + (UnRate / 100)))).toFixed(2)); //قيمة الجامعة
    CalcContarctNet();
}

function CalcIns() {
    var VatIns, UnAmount;
    VatIns = 0;
    UnAmount = $('#ContentPlaceHolder1_DyAttribute_d885e546_abea_4ca2_b2f8_b6ad5439b235').val(); //نسبة الجامعة
    if ($('#ContentPlaceHolder1_DyAttribute_0f65cb24_c1cb_4613_b017_f950f27a7e55').val() !== '') { //نسبة المعهد
        VatIns = $('#ContentPlaceHolder1_DyAttribute_0f65cb24_c1cb_4613_b017_f950f27a7e55').val(); //نسبة المعهد
    }   
    $('#ContentPlaceHolder1_DyAttribute_b10ee749_0ce9_4def_8086_0dafb394efb5').val((UnAmount * (VatIns / 100)).toFixed(2)); //قيمة المعهد
    CalcContarctNet();
}













$(function () {

    $("#ContentPlaceHolder1_DyAttribute_f0862497_8a91_4abd_8f03_675ad13c01ae").bind("change", CalcVat); //نسبة الضريبة
    $("#ContentPlaceHolder1_DyAttribute_36979403_cd26_488c_8c1d_6785e19c4c3b").bind("change", CalcContarctNet); //قيمة الضريبة
    $("#ContentPlaceHolder1_DyAttribute_fa8bec9d_4b78_4a7d_8f77_7f3eb4159e29").bind("change", CalcUnv);  //نسبة الجامعة
    $("#ContentPlaceHolder1_DyAttribute_abd229c0_4cc1_4a10_b325_d3a146c2b563").bind("change", CalcContarctNet); //قيمة  الجامعة
    $("#ContentPlaceHolder1_DyAttribute_bd8565bb_88eb_44e9_a821_f138fd04abbc").bind("change", CalcIns); //نسبة المعهد
    $("#ContentPlaceHolder1_DyAttribute_e822bd04_6991_48a9_8f74_b07fcdeb06e1").bind("change", CalcContarctNet); //قيمة المعهد
    $("#ContentPlaceHolder1_DyAttribute_02809e64_6a1b_4e33_b971_f652bc4ca792").bind("change", CalcContarctNet);     //صافي المشروع
    $("#ContentPlaceHolder1_txtProject_Value").bind("change", CalcContarctNet);    //قيمة العقد
});

function CalcVat() {
    var Vatrate, TotalContarct;
    Vatrate = 0;
    TotalContarct = $("#ContentPlaceHolder1_txtProject_Value").val();      //قيمة العقد
    if ($('#ContentPlaceHolder1_DyAttribute_f0862497_8a91_4abd_8f03_675ad13c01ae').val() !== '') { //نسبة الضريبة
        Vatrate = $('#ContentPlaceHolder1_DyAttribute_f0862497_8a91_4abd_8f03_675ad13c01ae').val(); //نسبة الضريبة
    }
    $('#ContentPlaceHolder1_DyAttribute_36979403_cd26_488c_8c1d_6785e19c4c3b').val((TotalContarct - (TotalContarct / (1 + (Vatrate / 100)))).toFixed(2)); //قيمة الضريبة
    CalcContarctNet();
}
function CalcContarctNet() {
    var Vatamount, unAmount, TotalContarct;
    Vatamount = 0;
    unAmount = 0;
    TotalContarct = 0;

    if ($('#ContentPlaceHolder1_txtProject_Value').val() !== '') {  //قيمة العقد
        TotalContarct = $('#ContentPlaceHolder1_txtProject_Value').val(); //قيمة العقد
    }


    if ($('#ContentPlaceHolder1_DyAttribute_36979403_cd26_488c_8c1d_6785e19c4c3b').val() !== '') { //قيمة الضريبة
        Vatamount = $('#ContentPlaceHolder1_DyAttribute_36979403_cd26_488c_8c1d_6785e19c4c3b').val(); //قيمة الضريبة
    }

    if ($('#ContentPlaceHolder1_DyAttribute_abd229c0_4cc1_4a10_b325_d3a146c2b563').val() !== '') { //قيمة الجامعة
        unAmount = $('#ContentPlaceHolder1_DyAttribute_abd229c0_4cc1_4a10_b325_d3a146c2b563').val();//قيمة الجامعة
    }


    $('#ContentPlaceHolder1_DyAttribute_02809e64_6a1b_4e33_b971_f652bc4ca792').val((TotalContarct - Vatamount - unAmount).toFixed(2)) //صافي المشروع
}
function CalcUnv() {

    var VatAmount, TotalContarct, UnRate, subtotal;
    VatAmount = 0;
    TotalContarct = $("#ContentPlaceHolder1_txtProject_Value").val(); //قيمة العقد
    VatAmount = $("#ContentPlaceHolder1_DyAttribute_36979403_cd26_488c_8c1d_6785e19c4c3b").val(); //قيمة الضريبة
    subtotal = TotalContarct - VatAmount
    if ($('#ContentPlaceHolder1_DyAttribute_fa8bec9d_4b78_4a7d_8f77_7f3eb4159e29').val() !== '') { //نسبة الجامعة
        UnRate = $('#ContentPlaceHolder1_DyAttribute_fa8bec9d_4b78_4a7d_8f77_7f3eb4159e29').val(); //نسبة الجامعة
    }
    $('#ContentPlaceHolder1_DyAttribute_abd229c0_4cc1_4a10_b325_d3a146c2b563').val((subtotal - (subtotal / (1 + (UnRate / 100)))).toFixed(2)); //قيمة الجامعة
    CalcContarctNet();
}

function CalcIns() {
    var VatIns, UnAmount;
    VatIns = 0;
    UnAmount = $('#ContentPlaceHolder1_DyAttribute_abd229c0_4cc1_4a10_b325_d3a146c2b563').val(); //نسبة الجامعة
    if ($('#ContentPlaceHolder1_DyAttribute_bd8565bb_88eb_44e9_a821_f138fd04abbc').val() !== '') { //نسبة المعهد
        VatIns = $('#ContentPlaceHolder1_DyAttribute_bd8565bb_88eb_44e9_a821_f138fd04abbc').val(); //نسبة المعهد
    }
    $('#ContentPlaceHolder1_DyAttribute_e822bd04_6991_48a9_8f74_b07fcdeb06e1').val((UnAmount * (VatIns / 100)).toFixed(2)); //قيمة المعهد
    CalcContarctNet();
}

