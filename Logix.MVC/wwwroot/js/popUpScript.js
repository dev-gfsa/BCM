function GetItemsValue(value) {
    debugger;
    var url = '/popup/GetItemsValue';
    var inputField1 = $('#AmountInitial');
    var inputField2 = $('#AmountTransfersFrom');
    var inputField3 = $('#AmountTransfersTO');
    var inputField4 = $('#AmountReinforcements');
    var inputField5 = $('#AmountLinks');
    var inputField6 = $('#AmountDiscounts');
    var inputField7 = $('#AmountTotal');
  /*  var additionalField = $('#Sub-popup-name');*/

    $.ajax({
        url: url,
        type: 'POST',
        data: { Code: value },
        dataType: 'json',
        success: function (response) {
            var amountInitial = response.amountInitial;
            var amountTransfersFrom = response.amountTransfersFrom;
            var amountTransfersTo = response.amountTransfersTo;
            var amountReinforcements = response.amountReinforcements;
            var amountLinks = response.amountLinks;
            var amountDiscounts = response.amountDiscounts;
           /* var additionalValue = response.additionalValue;*/
            var amountTotal = response.amountTotal;

            console.log("amountInitial:", amountInitial);
            console.log("amountTransfersFrom:", amountTransfersFrom);
            //console.log("additionalValue:", additionalValue);

            inputField1.val(amountInitial);
            inputField2.val(amountTransfersFrom);
            inputField3.val(amountTransfersTo);
           
            inputField4.val(amountReinforcements);
            inputField5.val(amountLinks);
            inputField6.val(amountDiscounts);
            inputField7.val(amountTotal);
          /*  additionalField.val(additionalValue);*/

            console.log(response);

            console.log("GetItemsValue function called successfully");
        },
        error: function (xhr, status, error) {
            console.log(error);
        }
    });
}
function GetItemsValue2(value) {
    var url = '/popup/GetItemsValue';
    var inputField1 = $('#AmountInitial2');
    var inputField2 = $('#AmountTransfersFrom2');
    var inputField3 = $('#AmountTransfersTO2');
    var inputField4 = $('#AmountReinforcements2');
    var inputField5 = $('#AmountLinks2');
    var inputField6 = $('#AmountDiscounts2');
    var inputField7 = $('#AmountTotal2');
    /*  var additionalField = $('#Sub-popup-name');*/

    $.ajax({
        url: url,
        type: 'POST',
        data: { Code: value },
        dataType: 'json',
        success: function (response) {
            var amountInitial = response.amountInitial;
            var amountTransfersFrom = response.amountTransfersFrom;
            var amountTransfersTo = response.amountTransfersTo;
            var amountReinforcements = response.amountReinforcements;
            var amountLinks = response.amountLinks;
            var amountDiscounts = response.amountDiscounts;
            /* var additionalValue = response.additionalValue;*/
            var amountTotal = response.amountTotal;

            console.log("amountInitial:", amountInitial);
            console.log("amountTransfersFrom:", amountTransfersFrom);
            //console.log("additionalValue:", additionalValue);

            inputField1.val(amountInitial);
            inputField2.val(amountTransfersFrom);
            inputField3.val(amountTransfersTo);
            inputField4.val(amountReinforcements);
            inputField5.val(amountLinks);
            inputField6.val(amountDiscounts);
            inputField7.val(amountTotal);
            /*  additionalField.val(additionalValue);*/

            console.log(response);

            console.log("GetItemsValue function called successfully");
        },
        error: function (xhr, status, error) {
            console.log(error);
        }
    });
}
function GetExpensesAmount(value) {
    debugger;
    var url = '/popup/GetExpensesAmount';

    var inputField1 = $('#ExpensesAmount');
    var inputField2 = $('#AmountTotal');

    $.ajax({
        url: url,
        type: 'POST',
        data: { Code: value },
        dataType: 'json',
        success: function (response) {
            var ExpensesAmount = response.expensesAmount;
            var AmountTotal = response.amountTotal;

            inputField1.val(ExpensesAmount);
            inputField2.val(AmountTotal);

            console.log(response);

            console.log("GetItemsValue function called successfully");
        },
        error: function (xhr, status, error) {
            console.log(error);
        }
    });
}

// ===================== function to change ExchangeRate ======================================
$('#IDCurrency').change(function () {
    AddExchangeRate();
});

AddExchangeRate(); // this to call function on load the page
function AddExchangeRate() {
    console.log("=== start of: EditExchangeRate function in popUpScript.js file ===");
    var selectedValue = $("#IDCurrency").val();
   // var dateValue = $("#Date1").val();
    var inputField = $('#ExchangeRate'); // استهداف الحقل النصي
    var url = '/popup/GetExchangeRateValue';

    $.ajax({
        url: url,
        type: 'GET',
        data: { ID: selectedValue },
        dataType: 'json',
        success: function (data) {
            // Update the input field value
            inputField.val(data);
        },
        error: function (xhr, status, error) {
            console.error('Error:==<', error);
        }
    });
}
//=============================
$('#IDCurrency2').change(function () {
    EditExchangeRate();
});

function EditExchangeRate() {
    console.log("=== start of: EditExchangeRate function in popUpScript.js file ===");
    var selectedValue = $("#IDCurrency2").val();
    // var dateValue = $("#Date1").val();
    var inputField = $('#ExchangeRate2'); // استهداف الحقل النصي
    var url = '/popup/GetExchangeRateValue';

    $.ajax({
        url: url,
        type: 'GET',
        data: { ID: selectedValue },
        dataType: 'json',
        success: function (data) {
            // Update the input field value
            inputField.val(data);
        },
        error: function (xhr, status, error) {
            console.error('Error:==<', error);
        }
    });
}

