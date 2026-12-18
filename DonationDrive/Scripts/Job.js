$(document).ready(function () {
    $(".numberOnly").forceNumeric();

    $('.IsNumber').keypress(function (event) {
        return isNumber(event, this);
    });

    $('.IsNuberThreeDigit').keypress(function (events) {
        return IsNuberThreeDigit(event, this);
    });

    $('.IsNumberTwoDigit').keypress(function (events) {
        return IsNumberTwoDigit(event, this);
    });

    $("#OpenDate").datepicker({
        dateFormat: 'dd-M-yy',
        changeYear: true,
        changeMonth: true,
        minDate: 0,
        onSelect: function (selected) {
            var dt = new Date(selected);
            dt.setDate(dt.getDate() + 1);
            $("#CloseDate").datepicker("option", "minDate", dt);
        }
    });
    $("#CloseDate").datepicker({
        dateFormat: 'dd-M-yy',
        changeYear: true,
        changeMonth: true,
        //maxDate: 0,
        onSelect: function (selected) {
            var dt = new Date(selected);
            dt.setDate(dt.getDate() - 1);
            $("#OpenDate").datepicker("option", "maxDate", dt);
        }
    });

    $("#form").submit(function (e) {

        if ($("#JobTitle").val() == "") {
            toastr.warning("Job Title is Required", "IJP");
            return false;
        }

        if ($("#Position").val() == "") {
            toastr.warning("Position is Required", "IJP");
            return false;
        }

        if ($("#Grade").val() == "") {
            toastr.warning("Grade is Required", "IJP");
            return false;
        }

        if ($("#Vertical").val() == "") {
            toastr.warning("Vertical is Required", "IJP");
            return false;
        }

        if ($("#JobType").val() == "") {
            toastr.warning("JobType is Required", "IJP");
            return false;
        }

        if ($("#Location").val() == "") {
            toastr.warning("Location is Required", "IJP");
            return false;
        }

        if ($("#OpenDate").val() == "") {
            toastr.warning("Open Date is Required", "IJP");
            return false;
        }

        if ($("#CloseDate").val() == "") {
            toastr.warning("Close Date is Required", "IJP");
            return false;
        }
        if ($("#file").val() == "" && $("#JobId").val()==0) {
            toastr.warning("Please select file.!!", "IJP");
            return false;
        }
        if ($("#NoOfPostion").val() == "") {
            toastr.warning("No Of Postion is Required", "IJP");
            return false;
        }

        if ($("#NoOfYearExperiance").val() == "") {
            toastr.warning("No Of Year Experiance is Required", "IJP");
            return false;
        }

        if ($("#ReqQualification").val() == "") {
            toastr.warning("Qualification is Required", "IJP");
            return false;
        }
    });

    $("#btnReset").click(function () {
        debugger;
        $("input:text").val("");
        $("#ReqQualification").val("");
        $("#file").val("");
    });
});