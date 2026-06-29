$.validator.addMethod('requiredselect', function (value, element, params) {

    var requiredValue = $(element).data('val-requiredselect-value');
    return value != requiredValue;
});

$.validator.unobtrusive.adapters.add('requiredselect', [], function (options) {
    options.rules['requiredselect'] = {};
    options.messages['requiredselect'] = options.message;
});


// ===================== date validation =========================
$.validator.addMethod('customdaterequired', function (value, element, params) {
    // Implement the client-side validation logic here
    var isValid = false;

    if (value != null && value != "") {
        var regex = /^\d{4}\/\d{2}\/\d{2}$/;

        if (regex.test(value)) {
            var dateValue = new Date(value);

            if (!isNaN(dateValue)) {
                isValid = true;
            }
        }
    }

    return isValid;
});

$.validator.unobtrusive.adapters.add('customdaterequired', [], function (options) {
    options.rules['customdaterequired'] = {};
    options.messages['customdaterequired'] = options.message;
});
// Trigger validation on change event of <select> elements
$(document).ready(function () {

    $('select[data-val-requiredselect]').change(function () {
        $(this).valid();
    });
});

$.validator.unobtrusive.options = {
    errorPlacement: function (error, element) {
        var validationFor = $(element).attr("id");       
        if (validationFor) {
            $("span[data-valmsg-for='" + validationFor + "']").text("*");
        }

    },
    success: function (label) {
        
        var validationFor = $(label).attr("id");
        var result = validationFor.replace(/-error/g, "");
        console.log("====lable: ", result);
        if (validationFor) {
            $("span[data-valmsg-for='" + result + "']").text("");
        }
    }
};

//========= custom required ===================
// Register the custom client-side validator
$.validator.addMethod("customrequired", function (value, element, params) {
    return !(value === null || value == "");
});

// Register the adapter for the custom client-side validator
$.validator.unobtrusive.adapters.add("customrequired", [], function (options) {
    options.rules["customrequired"] = {};
   
    options.messages["customrequired"] = options.message;
    console.log("---===-= error placement: ", options.errorPlacement);
});




$("form").validate();