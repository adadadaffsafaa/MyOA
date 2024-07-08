var isNeedRemindStr = $("#IsNeedRemindStr").val();
$("#IsNeedRemind").val(isNeedRemindStr);
if (isNeedRemindStr == "是") {
    $("#OnRemindDeadline").show();
}

var commissionOneStateStr = $("#CommissionOneStateStr").val();
$("#CommissionOneState").val(commissionOneStateStr);

var commissionTwoStateStr = $("#CommissionTwoStateStr").val();
$("#CommissionTwoState").val(commissionTwoStateStr);

var carTypeStr = $("#CarTypeStr").val();
$("#CarType").val(carTypeStr);

var entryTypeNameStr = $("#EntryTypeNameStr").val();
var option = new Option(entryTypeNameStr, true);
$("#EntryType").append(option);
$("#EntryType").trigger('change');
$("#EntryTypeName").val(entryTypeNameStr);

var realityCollectionPeopleStr = $("#RealityCollectionPeopleStr").val();
var realityCollectionPeopleIdStr = $("#RealityCollectionPeopleIdStr").val();
var option = new Option(realityCollectionPeopleStr, true);
$("#RealityCollectionPeople").append(option);
$("#RealityCollectionPeople").trigger('change');
$("#RealityCollectionPeopleExt").val(realityCollectionPeopleStr);
$("#RealityCollectionPeopleId").val(realityCollectionPeopleIdStr);

var belongsPersonStr = $("#BelongsPersonStr").val();
var belongsPersonIdStr = $("#BelongsPersonIdStr").val();
var option = new Option(belongsPersonStr, true);
$("#BelongsPerson").append(option);
$("#BelongsPerson").trigger('change');
$("#BelongsPersonExt").val(belongsPersonStr);
$("#BelongsPersonId").val(belongsPersonIdStr);

$('#PurchaseDate').datetimepicker({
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

$('#InSuranceExpireDate').datetimepicker({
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


$('#EntryType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=入账方式',
        dataType: 'json'
    }
});

$("#EntryType").on("change", function (e) {
    var entryType = $(this).val();
    if (entryType != "" && entryType != null) {
        $("#EntryTypeName").val($("#EntryType").select2("data")[0].text);
    }
    else {
        $("#EntryTypeName").val("");
    }
});

$("#InSuranceCompanyName").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "保险公司名称" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=InSuranceCompanyName&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$('#RealityCollectionPeople').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#RealityCollectionPeople").on("change", function (e) {
    var realityCollectionPeopleId = $(this).val();
    if (!common.isEmpty(realityCollectionPeopleId)) {
        $("#RealityCollectionPeopleId").val(realityCollectionPeopleId);
        $("#RealityCollectionPeopleExt").val($("#RealityCollectionPeople").select2("data")[0].text);
    }
    else {
        $("#RealityCollectionPeopleId").val("");
        $("#RealityCollectionPeopleExt").val("");
    }
});

$('#BelongsPerson').select2({
    placeholder: "请选择所属人",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#BelongsPerson").on("change", function (e) {
    var belongsPersonId = $(this).val();
    if (!common.isEmpty(belongsPersonId)) {
        $("#BelongsPersonId").val(belongsPersonId);
        $("#BelongsPersonExt").val($("#BelongsPerson").select2("data")[0].text);
    }
    else {
        $("#BelongsPersonId").val("");
        $("#BelongsPersonExt").val("");
    }
});

$("#IsNeedRemind").click(function (e) {
    var isNeedRemind = "";
    isNeedRemind = $('#IsNeedRemind').val();
    if (isNeedRemind == "是") {
        $("#OnRemindDeadline").show();
    } else {
        $("#OnRemindDeadline").hide();
    }
});

$("#btnAddSave").click(function (e) {

    var carType = $("#CarType").val();
    if (common.isEmpty(carType)) {
        layer.msg("车类型不能为空");
        return false;
    }

    var belongsPersonExt = $("#BelongsPersonExt").val();
    if (common.isEmpty(belongsPersonExt)) {
        layer.msg("所属人不能为空");
        return false;
    }

    var customerUnit = $("#CustomerUnit").val();
    if (common.isEmpty(customerUnit)) {
        layer.msg("客户公司名称不能为空");
        return false;
    }

    var inSuranceCompanyName = $("#InSuranceCompanyName").val();
    if (common.isEmpty(inSuranceCompanyName)) {
        layer.msg("保险公司名称不能为空");
        return false;
    }

    var purchaseDate = $("#PurchaseDate").val();
    if (common.isEmpty(purchaseDate)) {
        layer.msg("购买时间不能为空");
        return false;
    }

    var inSuranceExpireDate = $("#InSuranceExpireDate").val();
    if (common.isEmpty(inSuranceExpireDate)) {
        layer.msg("保险到期时间不能为空");
        return false;
    }

    var contactPerson = $("#ContactPerson").val();
    if (common.isEmpty(contactPerson)) {
        layer.msg("联系人不能为空");
        return false;
    }

    var contactNumber = $("#ContactNumber").val();
    if (isNaN(contactNumber)) {
        layer.msg("联系人电话必须为数字");
        return false;
    } else if (contactNumber.toString().length != 11) {
        layer.msg("联系人电话必须为11位数字");
        return false;
    }

    var entryTypeName = $("#EntryTypeName").val();
    if (common.isEmpty(entryTypeName)) {
        layer.msg("入账方式不能为空");
        return false;
    }

    var realityCollectionPeopleExt = $("#RealityCollectionPeopleExt").val();
    if (common.isEmpty(realityCollectionPeopleExt)) {
        layer.msg("实际收款人不能为空");
        return false;
    }

    var isNeedRemind = $("#IsNeedRemind").val();
    if (isNeedRemind == "是") {
        var remindDeadline = $("#RemindDeadline").val();

        if (isNaN(remindDeadline)) {
            layer.msg("请输入整数");
            return false;
        } else if (remindDeadline == 0) {
            layer.msg("提醒的期限不能为0");
            return false;
        } else if (remindDeadline < 0) {
            layer.msg("提醒的期限不能小于0");
            return false;
        } else if ((remindDeadline.toString()).indexOf(".") != -1) { //判断金额里是否有小数部分
            layer.msg("不能输入小数");
            return false;
        }
    } else {
        $("#RemindDeadline").val(0);
    }
    OneStopInSuranceEntryEdit();
});


function OneStopInSuranceEntryEdit() {

    $.ajax({
        url: '/InSurance/OneStopInSuranceEntryEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromOneStopInSuranceEntryEdit').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('更新成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('更新失败！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});

function searchData() {
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        CarNum: $("#CarNum").val(),
    };
}

//导入
function Upload() {
    var id = $("#Id").val();
    $("#btnUpload1").show();
    $("#btnUpload").hide();
    var height = $(window).height();
    var width = $(window).width();
    var htmlValue = '<div class="loading_masker" style="height:' + height + 'px;width:' + width + 'px;position:fixed;top:0px;left:0px;text-align:center;verticle-align:middle;"><img style="margin-top:400px;" src="https://hf.egongli.net/js/plugins/layer/skin/default/loading-0.gif"><div>';
    $("#aaa").append(htmlValue);

    var fileUpload = $("#input-b9").get(0);
    var files = fileUpload.files;
    var data = new FormData();
    data.append("保险表id", id);
    for (var i = 0; i < files.length; i++) {
        data.append(files[i].name, files[i]);
    }

    $.ajax({
        type: "POST",
        url: "/InSurance/UploadFilesCheck",
        contentType: false,
        processData: false,
        data: data,
        success: function (message) {

            if (message != "校验成功") {
                alert(message);
            }
            else {
                $.ajax({
                    type: 'POST',
                    url: "/InSurance/SaveUploadFilesData",	//这是后端接口的url
                    contentType: false,
                    processData: false,
                    data: data,
                    async: false,
                    success: function (res) {
                        alert(res);
                        $("#table_list").trigger("reloadGrid");
                    },
                });
            }

            $("#btnUpload").show();
            $("#btnUpload1").hide();
        },
        error: function () {
            //debugger
            $("#btnUpload").show();
            $("#btnUpload1").hide();
            alert("文件上传错误");
        }
    });
}

function deleteCarModel(oneStopinSuranceId, carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否删除" + carNum + "车辆下的所有保险种类数据", {
        title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/InSurance/DelOneStopinSuranceCarData',	//这是后端接口的url
            data: { oneStopinSuranceId: oneStopinSuranceId, carNum: carNum},
            success: function (data) {
                if (data) {
                    layer.msg("删除完成");
                    $("#table_list").trigger("reloadGrid");
                }
            },
        });
    })
}
function editCarNumModel(id, carNum) {
    parent.layer.open({
        title: "一站式服务保险车牌号编辑",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/InSurance/OneStopinSuranceCarNumEdit?id=' + id + "&carNum=" + carNum],
        area: ['60%', '40%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

function deletSuranceTypeseModel(id, carNum, inSuranceTypes) {
    //弹窗提示信息框
    parent.layer.confirm("是否删除"+carNum+"的" + inSuranceTypes + "数据", {
        title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/InSurance/DelOneStopinSuranceTypeData',	//这是后端接口的url
            data: { id: id },
            success: function (data) {
                if (data) {
                    layer.msg("删除完成");
                    $("#table_list").trigger("reloadGrid");
                }
            },
        });
    })
}

function editSuranceTypesModel(id) {
    parent.layer.open({
        title: "一站式服务保险类型编辑",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/InSurance/OneStopinSuranceTypeDataEdit?Id=' + id],
        area: ['90%', '85%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

$(document).ready(function () {
    var id = $("#Id").val();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/InSurance/GteOneStopinSuranceCarData?Id=' + id,
        colNames: ['操作', '车牌号', '车载号', '购买保险种类数', '总保费', "返点总金额", "支出总金额", "总利润",'保险表id'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 180, frozen: false, sortable: false },
            { name: 'carNum', index: 'carNum', width: 180, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 180, hidden: common.fieldVisible('TerminalID') },
            { name: 'purchaseSuranceNum', index: 'purchaseSuranceNum', width: 180, hidden: common.fieldVisible('PurchaseSuranceNum') },
            { name: 'inSuranceTotalFees', index: 'inSuranceTotalFees', width: 150, hidden: common.fieldVisible('InSuranceTotalFees') },
            { name: 'commissionOneMoney', index: 'commissionOneMoney', width: 150, hidden: common.fieldVisible('CommissionOneMoney') },
            { name: 'commissionTwoMoney', index: 'commissionTwoMoney', width: 150, hidden: common.fieldVisible('CommissionTwoMoney') },
            { name: 'profit', index: 'profit', width: 150, hidden: common.fieldVisible('Profit') },
            { name: 'oneStopinSuranceId', index: 'oneStopinSuranceId', width: 180, hidden: true },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery("#table_list").jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var carNum = allRowsInGrid[i].carNum;
                var oneStopinSuranceId = allRowsInGrid[i].oneStopinSuranceId;

                var auditAction = "";
                auditAction += "<div style='text-align: center;'>";
                auditAction += "<a onclick=\"editCarNumModel('" + id + "','" + carNum  + "')\" style='color:#337ab7'>更新车牌</a>";
                auditAction += "<a onclick=\"deleteCarModel('" + oneStopinSuranceId + "','" + carNum  + "')\" style='color:#337ab7;margin-left:20px'>删除车辆</a>";
                auditAction += "</div>";

                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
            }
           
        },
        subGrid: true, // (1)开启子表格支持
        subGridRowExpanded: function (id, row_id) {  // (2)子表格容器的id和需要展开子表格的行id，将传入此事件函数
            var table_id;
            table_id = id + "_t";   // (3)根据subgrid_id定义对应的子表格的table的id  

            var pager_id;
            pager_id = id + "_pgr"  // (5)根据subgrid_id定义对应的子表格的pager的id  

            // (6)动态添加子报表的table和pager   
            $("#" + id).html("<table id='" + table_id + "' class='scroll'></table><div id='" + pager_id + "' class='scroll'></div>");

            // (7)创建jqGrid对象   
            $("#" + table_id).jqGrid({
                rownumbers: false,  //隐藏序列号
                rownumWidth: 50,　　//序号列宽
                url: "/InSurance/GteOneStopinSuranceTypeData?id=" + row_id ,  // (7)子表格数据对应的url，注意传入的contact.id参数
                datatype: "json",
                colNames: ['操作', '保险种类', '保单金额', '返点比例', '返点金额', '支出比例', '支出金额', '利润', '车牌号'],
                colModel: [
                    { name: 'auditAction', index: 'auditAction', width: 180, frozen: false, sortable: false },
                    { name: 'inSuranceTypes', index: 'inSuranceTypes', width: 230, hidden: common.fieldVisible('InSuranceTypes') },
                    { name: 'inSuranceFees', index: 'inSuranceFees', width: 130, hidden: common.fieldVisible('InSuranceFees') },
                    { name: 'commissionOneRatio', index: 'commissionOneRatio', width: 130, hidden: common.fieldVisible('CommissionOneRatio') },
                    { name: 'commissionOneMoney', index: 'commissionOneMoney', width: 130, hidden: common.fieldVisible('CommissionOneMoney') },
                    { name: 'commissionTwoRatio', index: 'commissionTwoRatio', width: 130, hidden: common.fieldVisible('CommissionTwoRatio') },
                    { name: 'commissionTwoMoney', index: 'commissionTwoMoney', width: 130, hidden: common.fieldVisible('CommissionTwoMoney') },
                    { name: 'profit', index: 'profit', width: 130, hidden: common.fieldVisible('Profit') },
                    { name: 'carNum', index: 'carNum', width: 130, hidden: true },
                ],
                gridComplete: function () {
                    var dataIDs = jQuery("#" + table_id).jqGrid('getDataIDs');
                    var allRowsInGrid = jQuery("#" + table_id).jqGrid('getRowData');
                    for (var i = 0; i < dataIDs.length; i++) {
                        var ids = dataIDs[i];
                        var id = ids.split("|");
                        var inSuranceTypes = allRowsInGrid[i].inSuranceTypes;
                        var carNum = allRowsInGrid[i].carNum;

                        var auditAction = "";
                        //更新行的值，rowid为行id。
                        //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                        //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                        jQuery("#" + table_id).setRowData(dataIDs[i], false, { height: 55 });

                        auditAction += "<div style='text-align: center;'>";

                        auditAction += "<a onclick=\"editSuranceTypesModel('" + id + "')\" style='color:#337ab7'>编辑险种</a>";

                        auditAction += "<a onclick=\"deletSuranceTypeseModel('" + id + "','" + carNum + "','" + inSuranceTypes + "')\" style='color:#337ab7;margin-left:20px'>删除</a>";

                        auditAction += "</div>";

                        jQuery("#" + table_id).jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
                    }
                },
                styleUI: 'Bootstrap',
                prmNames: { search: "search" },
                pager: pager_id,
                viewrecords: true,
                height: "100%",
                rowNum: 5
            });
        }
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});