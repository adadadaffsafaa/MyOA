var industryRight = $("#IndustryRight").val();
var personalRight = $("#PersonalRight").val();

$('#CustomerType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypesCustomer?a=客户类型',
        dataType: 'json'
    }
});

$("#CustomerType").on("change", function (e) {
    var customerType = $(this).val();
    if (customerType != "" && customerType != null) {
        $("#CustomerTypeName").val($("#CustomerType").select2("data")[0].text);
    } else {
        $("#CustomerTypeName").val("");
    }
});

//回款时间上月时间
$("#onMonth").click(function () {
    var onDate = new Date();
    onFullYear = onDate.getFullYear(),
    onMont = onDate.getMonth();
    var onFirstDay = new Date(onFullYear, onMont - 1, 1).format('yyyy-MM-dd');
    var onLastDay = new Date(onFullYear, onMont, 0).format('yyyy-MM-dd');
    $("#StartEntryDate").val(onFirstDay);
    $("#EndEntryDate").val(onLastDay);
   
});
//回款时间本月时间
$("#rootMonth").click(function () {
    var rootDate = new Date();
    rootFullYear = rootDate.getFullYear(),
    rootMont = rootDate.getMonth();
    var rootFirstDay = new Date(rootFullYear, rootMont, 1).format('yyyy-MM-dd');
    var rootLastDay = new Date(rootFullYear, rootMont + 1, 0).format('yyyy-MM-dd');
    $("#StartEntryDate").val(rootFirstDay);
    $("#EndEntryDate").val(rootLastDay);
});

$('#StartEntryDate').datetimepicker({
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

$('#EndEntryDate').datetimepicker({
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

$('#BelongingBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#EntryBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

function searchData() {
    var json = filterJson();
    XPage.Search(json);
}
// 行业
function searchIselect() {
    $("#Filter").val("");
    $("#CarType").val("行业车");
    var json = filterJson();
    XPage.Search(json);
}

// 个人货车
function searchPselect() {
    $("#Filter").val("0");
    $("#CarType").val("个人货车");
    var json = filterJson();
    XPage.Search(json);
}

function filterJson() {
    return {
        CostomerUnit: $("#CostomerUnit").val(),
        CustomerType: $("#CustomerTypeName").val(),
        StartEntryDate: $("#StartEntryDate").val(),
        EndEntryDate: $("#EndEntryDate").val(),
        CarType: $("#CarType").val(),
        Filter: $("#Filter").val(),
        CarNum : $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        EntryBusinessId: $("#EntryBusinessId").val(),

    };
}

//Iselectbol为true显示行业的列表头，反之Pselectbol为true显示个人货车的列表头
var url = '/RecordEntry/GetListWithPager';
var Iselectbol = false;
var Pselectbol = true;
filter(url, Iselectbol, Pselectbol);

$("#Iselect").click(function () {
    $("#CarType").val("行业车");
    $("#demo").show();//控制单选框的显示与隐藏
    $("#Customer").prop("checked", true);//切换单选框的状态
    $("#Vehicle").prop("checked", false);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    $("#SelectsDiv").hide();
    $('.text input').val('');//清空输入框的值
    $('.text select').val(null).trigger("change");//清除下拉框选中的值
    document.getElementById('Iselect').style.backgroundColor = '#3aa0ff'; //修改按钮颜色
    document.getElementById('Pselect').style.backgroundColor = '#f7f7f7';
    url = '/RecordEntry/GetListWithPager';
    Iselectbol = false;
    Pselectbol = true;
    filter(url, Iselectbol, Pselectbol);
});

$("#Pselect").click(function () {
    $("#CarType").val("个人车辆");
    let carType = $("#CarType").val();
    $("#demo").hide();
    $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    $("#SelectsDiv").show();
    $('.text input').val('');//清空输入框的值
    $('.text select').val(null).trigger("change");//清除下拉框选中的值
    document.getElementById('Pselect').style.backgroundColor = '#3aa0ff'; //修改按钮颜色
    document.getElementById('Iselect').style.backgroundColor = '#f7f7f7';
    url = '/RecordEntry/GetListVehicle?CarType=' + carType;
    Iselectbol = true;
    Pselectbol = false;
    filter(url, Iselectbol, Pselectbol);
});

$("#Customer").click(function () {
    $('.text input').val('');//清空输入框的值
    $('.text select').val(null).trigger("change");//清除下拉框选中的值
    $("#table_list").setGridHeight($(window).height() * 0.7);
    $("#SelectsDiv").hide();
    url = '/RecordEntry/GetListWithPager';
    Iselectbol = false;
    Pselectbol = true;
    filter(url, Iselectbol, Pselectbol);
});

$("#Vehicle").click(function () {
    $("#CarType").val("行业车");
    let carType = $("#CarType").val();
    $('.text input').val('');//清空输入框的值
    $('.text select').val(null).trigger("change");//清除下拉框选中的值
    $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    $("#SelectsDiv").show();
    url = '/RecordEntry/GetListVehicle?CarType=' + carType;
    Iselectbol = true;
    Pselectbol = false;
    filter(url, Iselectbol, Pselectbol);
});

//判断搜索按钮是否点击，点击就重新统计模块的数量
$("#btnSearch").click(function () {
    filterQuantity();
});

//统计模块数量方法
function filterQuantity() {

    var Unit = $("#CostomerUnit").val();  // (4)拿到搜索框的值
    var Type = $("#CustomerTypeName").val();
    var StartDate = $("#StartEntryDate").val();
    var EndDate = $("#EndEntryDate").val();

    $.ajax({
        url: "/RecordEntry/Quantity?CostomerUnit=" + Unit + "&CustomerType=" + Type + "&StartEntryDate=" + StartDate + "&EndEntryDate=" + EndDate,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            var arr = req.split(";");
            $("#fontIselect").text(arr[0]);
            $("#fontPselect").text(arr[1]);
        },
    });
}

function filter(url, Iselectbol, Pselectbol) {

    //强制清除容器的html,这个标签在渲染表格后由jqgrid创建的表格最外层标签
    $("#gbox_table_list").remove();
    //重新创建标签
    $("#jqGrid_wrapper").append('<table id="table_list"></table><div id="pager_list"></div>');

    $(document).ready(function () {
        var Unit = $("#CostomerUnit").val();  // (4)拿到搜索框的值
        var Type = $("#CustomerTypeName").val();
        var StartDate = $("#StartEntryDate").val();
        var EndDate = $("#EndEntryDate").val();

        $.ajax({

            url: "/RecordEntry/Quantity?CostomerUnit=" + Unit + "&CustomerType=" + Type + "&StartEntryDate=" + StartDate + "&EndEntryDate=" + EndDate,    //请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            type: "GET",   //请求方式
            success: function (req) {
                var arr = req.split(";");
                $("#fontIselect").text(arr[0]);
                $("#fontPselect").text(arr[1]);
            },
        });

        var config = {
            title: '列表',
            shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
            autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
            autoScroll: false,
            frozen: true,
            url: url,
            colNames: ['客户全称', '客户类型', '回款类型', '车辆总数', '入账车辆总数', '入账总金额', '入账时间', '入账业务员', '入账金额', '优惠总金额', '优惠总月数', '车牌号', '车载号', '入账时间', '入账方式','所属业务员'],
            colModel: [
                { name: 'costomerUnit', index: 'costomerUnit', width: 310, hidden: common.fieldVisible('CostomerUnit') },
                { name: 'customerType', index: 'customerType', width: 180, hidden: common.fieldVisible('CustomerType') },
                { name: 'costType', index: 'costType', width: 180, hidden: common.fieldVisible('CostType') },
                { name: 'carSum', index: 'carSum', width: 180, hidden: common.fieldVisible('CarSum'), hidden: Iselectbol },
                { name: 'entryCarNum', index: 'entryCarNum', width: 180, hidden: common.fieldVisible('EntryCarNum'), hidden: Iselectbol },
                { name: 'entryAmounts', index: 'entryAmounts', width: 180, hidden: common.fieldVisible('EntryAmounts'), hidden: Iselectbol },
                {
                    name: 'entryDate',
                    index: 'entryDate',
                    width: 100,
                    formatter: "date",
                    formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                    hidden: common.fieldVisible('EntryDate'),
                    hidden: Iselectbol
                },
                { name: 'entryBusiness', index: 'entryBusiness', width: 180, hidden: common.fieldVisible('EntryBusiness') },
                { name: 'entryAmount', index: 'entryAmount', width: 180, hidden: common.fieldVisible('EntryAmount'), hidden: Pselectbol },
                { name: 'preferentialAmount', index: 'preferentialAmount', width: 180, hidden: common.fieldVisible('PreferentialAmount') },
                { name: 'preferentialMonths', index: 'preferentialMonths', width: 180, hidden: common.fieldVisible('PreferentialMonths') },
                { name: 'carNum', index: 'carNum', width: 180, hidden: common.fieldVisible('CarNum'), hidden: Pselectbol },
                { name: 'terminalID', index: 'terminalID', width: 180, hidden: common.fieldVisible('TerminalID'), hidden: Pselectbol },
                {
                    name: 'entryDate',
                    index: 'entryDate',
                    width: 100,
                    formatter: "date",
                    formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                    hidden: common.fieldVisible('EntryDate'),
                    hidden: Pselectbol
                },
                { name: 'entryType', index: 'entryType', width: 180, hidden: common.fieldVisible('EntryType'), hidden: Pselectbol },
                { name: 'belongingBusiness', index: 'belongingBusiness', width: 180, hidden: common.fieldVisible('BelongingBusiness') },
            ],
            subGrid: Pselectbol, // (1)开启子表格支持
            subGridRowExpanded: function (id, row_id) {  // (2)子表格容器的id和需要展开子表格的行id，将传入此事件函数
                var table_id;
                table_id = id + "_t";   // (3)根据subgrid_id定义对应的子表格的table的id  

                var Unit = $("#CostomerUnit").val();  // (4)拿到搜索框的值
                var Type = $("#CustomerTypeName").val();
                var StartDate = $("#StartEntryDate").val();
                var EndDate = $("#EndEntryDate").val();

                var pager_id;
                pager_id = id + "_pgr"  // (5)根据subgrid_id定义对应的子表格的pager的id  

                // (6)动态添加子报表的table和pager   
                $("#" + id).html("<table id='" + table_id + "' class='scroll'></table><div id='" + pager_id + "' class='scroll'></div>");

                // (7)创建jqGrid对象   
                $("#" + table_id).jqGrid({
                    rownumbers: false,  //隐藏序列号
                    rownumWidth: 50,　　//序号列宽
                    url: "/RecordEntry/Detailed?CostomerUnit=" + Unit + "&id=" + row_id + "&CustomerType=" + Type + "&StartEntryDate=" + StartDate + "&EndEntryDate=" + EndDate,  // (7)子表格数据对应的url，注意传入的contact.id参数
                    datatype: "json",
                    colNames: ['车牌号', '自编号', '车载号', '应回款时间', '入账时间', '下次缴费时间', '入账业务员', "入账方式", '入账金额', '优惠金额', '优惠月数'],
                    colModel: [
                        { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
                        { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 80, hidden: common.fieldVisible('SelfMadeNumber') },
                        { name: 'terminalID', index: 'terminalID', width: 170, hidden: common.fieldVisible('TerminalID') },
                        {
                            name: 'receivablesTime',
                            index: 'receivablesTime',
                            width: 100,
                            formatter: "date",
                            formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                            hidden: common.fieldVisible('ReceivablesTime')
                        },
                        {
                            name: 'entryDate',
                            index: 'entryDate',
                            width: 100,
                            formatter: "date",
                            formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                            hidden: common.fieldVisible('EntryDate')
                        },
                        {
                            name: 'nextTimePayDate',
                            index: 'nextTimePayDate',
                            width: 100,
                            formatter: "date",
                            formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                            hidden: common.fieldVisible('NextTimePayDate')
                        },
                        { name: 'entryBusiness', index: 'entryBusiness', width: 100, hidden: common.fieldVisible('EntryBusiness') },
                        { name: 'entryType', index: 'entryType', width: 100, hidden: common.fieldVisible('EntryType') },
                        { name: 'entryAmount', index: 'entryAmount', width: 100, hidden: common.fieldVisible('EntryAmount') },
                        { name: 'preferentialAmount', index: 'preferentialAmount', width: 100, hidden: common.fieldVisible('PreferentialAmount') },
                        { name: 'preferentialMonths', index: 'preferentialMonths', width: 100, hidden: common.fieldVisible('PreferentialMonths') },
                    ],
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

        $("#Iselect").bind("click", searchIselect);
        $("#Pselect").bind("click", searchPselect);
        $("#btnSearch").bind("click", searchData);
        $("#table_list").setGridHeight($(window).height() * 0.7);
        //冻结列
        $("#table_list").jqGrid('setFrozenColumns');
        $(".frozen-div").css("top", "0px");
        $(".frozen-bdiv").css("top", "38.5px");
    });
}