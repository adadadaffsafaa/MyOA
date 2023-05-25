var oneStopType = "保险";

$("#OneStopInSurance").click(function () {
    oneStopType = $("#OneStopInSurance").val();
});

$("#OneStopAnnualAudit").click(function () {
    oneStopType = $("#OneStopAnnualAudit").val();
});

$("#btnSearch").click(function (e) {
    var url = '/OneStop/OneStopInSuranceBatchEntry';
    var titleName = "一站式服务保险批量入账";
    
    //根据不同的选项进入不同的入账页面
    if (oneStopType == "保险")
    {
        url = '/OneStop/OneStopInSuranceBatchEntry';
        titleName = "一站式服务保险批量入账";

    }else if (oneStopType == "年审")
    {
        url = '/OneStop/OneStopAnnualAuditBatchEntry';
        titleName = "一站式服务年审批量入账";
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