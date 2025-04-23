var editRight = $("#EditRight").val();
var editBelongingBusinessRight = $("#EditBelongingBusinessRight").val();
var addRight = $("#AddRight").val();

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#CreatorId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#BelongingBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#StartCreateDateTime').datetimepicker({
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

$('#EndCreateDateTime').datetimepicker({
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

$("#btnAdd").click(function () {
    if (addRight != "'True'") {
        parent.layer.alert("没有操作权限");
    }
    else {
        parent.layer.open({
            title: "GPS续费证明选择车辆下单",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/GpsRenewalProve/Add'],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    }
});

function searchData() {
    var json = {
        CreatorId: $("#CreatorId").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        CarOwner: $("#CarOwner").val(),
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ProveNumber: $("#ProveNumber").val(),
        StartCreateDateTime: $("#StartCreateDateTime").val(),
        EndCreateDateTime: $("#EndCreateDateTime").val(),
        GeneratedState: $("#GeneratedState").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//编辑操作方法
function editModel(batchPlaceAnOrderId) {
    parent.layer.open({
        title: "编辑GPS续费证明",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/GpsRenewalProve/edit?batchPlaceAnOrderId=' + batchPlaceAnOrderId],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

//更改所属业务员操作
function editBelongingBusinessModel(batchPlaceAnOrderId) {
    parent.layer.open({
        title: "更改所属业务员",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/GpsRenewalProve/editBelongingBusiness?batchPlaceAnOrderId=' + batchPlaceAnOrderId],
        area: ['40%', '50%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/GpsRenewalProve/GetListWithPager',
        colNames: ['操作', '生成电子档状态', '车主/业主', '车牌号', '车辆数', '所属业务员', '下单人', '下单时间', '批量下单id'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 180, frozen: false, sortable: false },
            { name: 'generatedState', index: 'generatedState', width: 150, hidden: common.fieldVisible('GeneratedState') },
            { name: 'carOwner', index: 'carOwner', width: 220, hidden: common.fieldVisible('CarOwner') },
            { name: 'carNum', index: 'carNum', width: 250, hidden: common.fieldVisible('CarNum') },
            { name: 'carSum', index: 'carSum', width: 80, hidden: common.fieldVisible('CarSum') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 140, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'creator', index: 'creator', width: 140, hidden: common.fieldVisible('Creator') },
            { name: 'createDateTime', index: 'createDateTime', width: 150, hidden: common.fieldVisible('CreateDateTime') },
            { name: 'batchPlaceAnOrderId', index: 'batchPlaceAnOrderId', width: 350, hidden: common.fieldVisible('BatchPlaceAnOrderId'), hidden: true },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var batchPlaceAnOrderId = allRowsInGrid[i].batchPlaceAnOrderId;
                var generatedState = allRowsInGrid[i].generatedState;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";
                if (editRight == "'True'") {
                    auditAction += "<a onclick=\"editModel('" + batchPlaceAnOrderId + "')\" style='color:#337ab7'>操作</a>";
                }
                if (editBelongingBusinessRight == "'True'" && generatedState == "待生成") {
                    auditAction += "<a onclick=\"editBelongingBusinessModel('" + batchPlaceAnOrderId + "')\" style='color:#337ab7;margin-left:15px'>更改所属业务员</a>";

                }

                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
            }
        },
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});
