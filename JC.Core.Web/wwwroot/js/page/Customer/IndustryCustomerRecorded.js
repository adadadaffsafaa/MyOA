$("#btnQuery").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#StartNextTimePayDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#EndNextTimePayDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

function searchData() {
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("btnQuery").click();
}

function filterJson() {
    return {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        Field: "",
        Content: "",
        Separator: "",
    };
}

$(document).ready(function () {
    let costomerUnit = $("#CostomerUnit").val();
    let carCount = $("#CarCount").val(); 
    let feeType = $("#FeeType").val(); 
    let carType = $("#CarType").val();
    let industryCustomerAccountId = $("#IndustryCustomerAccountId").val(); 
    $("#FontCustomerUnit").text(costomerUnit);
    $("#FontCarCount").text(carCount);
    var config = {
        title: '列表',
        shrinkToFit: false, //当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true, //如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rowNum: carCount, //设置页面展示的数量，车辆数是多少就一页展示多少条
        rownumbers: true, //显示序列号
        rownumWidth: 60,　//序号列宽
        url: "/IndustryCustomerMessage/GetBasicInformation?FilterBasicInformationId=true&IndustryCustomerAccountId=" + industryCustomerAccountId + "&CostomerUnit=" + costomerUnit + "&FeeType=" + feeType + "&CarType=" + carType,
        colNames: ['车牌号', '自编号', '车载号', '下次缴费时间', '最后回款时间', '使用状态'],
        colModel: [
            { name: 'carNum', index: 'carNum', width: 200, hidden: common.fieldVisible('CarNum') },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 200, hidden: common.fieldVisible('SelfMadeNumber') },
            { name: 'terminalID', index: 'terminalID', width: 200, hidden: common.fieldVisible('TerminalID') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            {
                name: 'lastPayDate',
                index: 'lastPayDate',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastPayDate')
            },
            { name: 'useState', index: 'useState', width: 197, hidden: common.fieldVisible('UseState') },
        ],
    };

    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});

function AddSelectedCar() {
    let batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchEditDatas.Len > 0) {
        let costomerUnit = $("#CostomerUnit").val();
        let feeType = $("#FeeType").val();
        let money = $("#Money").val();
        let industryCustomerAccountId = $("#IndustryCustomerAccountId").val(); 
        let basicInformationIdArray = batchEditDatas.Data;
        $.ajax({
            type: 'POST',
            url: "/IndustryCustomerMessage/AddSelectedCar",
            dataType: 'json',
            traditional: true,
            data: { CostomerUnit: costomerUnit, FeeType: feeType, Money: money, IndustryCustomerAccountId: industryCustomerAccountId, BasicInformationIdArray: basicInformationIdArray },
            async: false,
            success: function (res) {
                if (res.length > 0) {
                    let item = res[0];
                    let receivablesMoney = item.receivablesMoney;
                    let feeType = item.feeType;
                    let arrayIndustryCarRecorded = JSON.parse(localStorage.getItem("arrayIndustryCarRecorded"));
                    let count = res.length + arrayIndustryCarRecorded.length; // 计算数量和（新增的数量加上已有的数量）
                    let money = Math.floor(item.receivablesMoney / count);
                    arrayIndustryCarRecorded.forEach(function (item) {
                        item.ReceivablesMoney = receivablesMoney;
                        item.Money = money;
                        item.MotorCade = item.MotorCade === null ? "" : item.MotorCade.replace(/\s+/g, "");
                        item.TerminalID = item.TerminalID === null ? "" : item.TerminalID.replace(/\s+/g, "");
                        if (feeType === "服务费") {
                            item.ServiceFee = money;
                        } else {
                            item.InstallFee = money;
                        }
                    })

                    res.forEach(element => {
                        let obj = Object.create(null);
                        obj.MotorCade = element.motorCade === null ? "" : element.motorCade.replace(/\s+/g, "");
                        obj.CarNum = element.carNum;
                        obj.TerminalID = element.terminalID === null ? "" : element.terminalID.replace(/\s+/g, "");
                        //对服务初始时间跟截至时间进行格式化只保留年月日
                        let serviceBeginTime = '';
                        let serviceEndTime = '';
                        if (element.serviceEndTime != null && element.serviceBeginTime != null) {
                            serviceBeginTime = "'" + element.serviceBeginTime + "'";
                            serviceEndTime = "'" + element.serviceEndTime + "'";
                            serviceBeginTime = /\d{4}-\d{1,2}-\d{1,2}/g.exec(serviceBeginTime)[0];
                            serviceEndTime = /\d{4}-\d{1,2}-\d{1,2}/g.exec(serviceEndTime)[0];
                        }
                        obj.ServiceBeginTime = serviceBeginTime;
                        obj.ServiceEndTime = serviceEndTime;
                        obj.Month = element.month;
                        obj.ServiceFee = element.serviceFee;
                        obj.InstallFee = element.installFee;
                        obj.Money = element.money;
                        obj.PreferentialAmount = element.preferentialAmount;
                        obj.PreferentialMonths = element.preferentialMonths;
                        obj.Remarks = element.remarks;
                        obj.Id = element.id;
                        obj.BasicinformationId = element.basicinformationId;
                        obj.CostomerUnit = element.costomerUnit;
                        obj.State = element.state;
                        obj.MemberShipGroup = element.memberShipGroup;
                        obj.CostomerType = element.costomerType;
                        obj.FirstSigner = element.firstSigner;
                        obj.FirstSigningTime = element.firstSigningTime;
                        obj.BelongingBusiness = element.belongingBusiness;
                        obj.SelfMadeNumber = element.selfMadeNumber;
                        obj.UseState = element.useState;
                        obj.FeeType = element.feeType;
                        obj.BusinessContacts = element.businessContacts;
                        obj.ReceivablesMoney = element.receivablesMoney;
                        obj.BelongingBusinessId = element.belongingBusinessId;
                        obj.InstallAccountId = element.installAccountId;
                        obj.FirstSignerId = element.firstSignerId;
                        obj.CarType = element.carType;
                        arrayIndustryCarRecorded.push(obj);
                    });

                    localStorage.setItem("arrayIndustryCarRecorded", JSON.stringify(arrayIndustryCarRecorded));
                }
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            },
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

$("#btnClose").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});