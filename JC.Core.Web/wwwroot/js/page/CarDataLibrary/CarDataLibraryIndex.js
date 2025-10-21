var addRight = $("#AddRight").val();
var editRight = $("#EditRight").val();

if (addRight == "'False'") {
    $("#btnAdd").hide();
}

$('#CreatorId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});


$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

// 搜索数据
function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        CreatorId: $("#CreatorId").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

// 添加模型
function addModel() {
    parent.layer.open({
        title: "添加车辆资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CarDataLibrary/Add'],
        area: ['60%', '70%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 编辑模型
function editModel(id) {
    parent.layer.open({
        title: "编辑车辆资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CarDataLibrary/Edit?id=' + id],
        area: ['60%', '70%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 删除模型
function deleteModel(id) {
    layer.confirm('确定要删除这条记录吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $.ajax({
            type: 'POST',
            url: '/CarDataLibrary/Delete',
            data: JSON.stringify([id]),
            contentType: 'application/json',
            success: function (data) {
                if (data.flag) {
                    layer.msg('删除成功');
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg('删除失败：' + data.msg);
                }
            },
            error: function () {
                layer.msg('删除失败');
            }
        });
        layer.close(index);
    });
}

// 批量删除
function delData() {
    var ids = $("#table_list").jqGrid('getGridParam', 'selarrrow');
    if (ids.length == 0) {
        layer.msg('请选择要删除的记录');
        return;
    }

    layer.confirm('确定要删除选中的记录吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $.ajax({
            type: 'POST',
            url: '/CarDataLibrary/Delete',
            data: JSON.stringify(ids),
            contentType: 'application/json',
            success: function (data) {
                if (data.flag) {
                    layer.msg('删除成功');
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg('删除失败：' + data.msg);
                }
            },
            error: function () {
                layer.msg('删除失败');
            }
        });
        layer.close(index);
    });
}


$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/CarDataLibrary/GetListWithPager',
        colNames: ['操作', '主键', '车牌号', '创建时间', '创建人', '更新时间', '更新人'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 150, frozen: false, sortable: false },
            { name: 'Id', index: 'Id', width: 60, hidden: true },
            { name: 'carNum', index: 'CarNum', width: 150, hidden: common.fieldVisible('CarNum') },
            { name: 'creator', index: 'Creator', width: 150, hidden: common.fieldVisible('Creator') },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: common.fieldVisible('createDateTime')
            },
            { name: 'updater', index: 'Updater', width: 150, hidden: common.fieldVisible('Updater') },
            {
                name: 'updateTime',
                index: 'updateTime',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: common.fieldVisible('updateTime')
            },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var arcovenantNum = allRowsInGrid[i].arcovenantNum;
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                var auditAction = "";

                auditAction += "<div style='text-align: center;'>";

                if (editRight == "'True'") {
                    auditAction += "<a onclick=\"editModel('" + id[0] + "')\" style='color:#337ab7;margin-left:25px'>编辑</a>";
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
