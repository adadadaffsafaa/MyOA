var oneStopType = "保险";

$("#OneStopQualification").click(function () {
    oneStopType = $("#OneStopQualification").val();
});

$("#OneStopInSurance").click(function () {
    oneStopType = $("#OneStopInSurance").val();
});

$("#OneStopAnnualDetection").click(function () {
    oneStopType = $("#OneStopAnnualDetection").val();
});

$("#OneStopBusinessLicense").click(function () {
    oneStopType = $("#OneStopBusinessLicense").val();
});

$("#OneStopTransfer").click(function () {
    oneStopType = $("#OneStopTransfer").val();
});

$("#OneStopAnnualAudit").click(function () {
    oneStopType = $("#OneStopAnnualAudit").val();
});

$("#btnSearch").click(function (e) {
    var url = '/OneStop/OneStopQualificationEntry';
    var titleName = "一站式服务从业资格证入账";
    
    //根据不同的选项进入不同的入账页面
    if (oneStopType == "一站式服务从业资格证" ) 
    {
        url = '/OneStop/OneStopQualificationEntry';
        titleName = "一站式服务从业资格证入账";

    } else if (oneStopType == "保险")
    {
        url = '/OneStop/OneStopInSuranceEntry';
        titleName = "一站式服务保险入账";

    } else if (oneStopType == "年检")
    {
        url = '/OneStop/OneStopAnnualDetectionEntry';
        titleName = "一站式服务年检入账";

    } else if (oneStopType == "工商营业执照")
    {
        url = '/OneStop/OneStopBusinessLicenseEntry';
        titleName = "一站式服务工商营业执照入账";

    } else if (oneStopType == "过户")
    {
        url = '/OneStop/OneStopTransferEntry';
        titleName = "一站式服务过户入账";

    } else if (oneStopType == "年审")
    {
        url = '/OneStop/OneStopAnnualAuditEntry';
        titleName = "一站式服务年审入账";
    }

    parent.layer.open({
        title: titleName,
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: [url],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});