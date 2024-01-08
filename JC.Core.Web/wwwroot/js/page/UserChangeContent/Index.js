var editRight = $("#EditRight").val();
var deleteRight = $("#DeleteRight").val();

function searchData() {
    var json = getJsonData();
    XPage.Search(json);
}

function getJsonData() {
    var json = {
        UserId: $("#UserId").val(),
    };
    return json;
}

$('#UserId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

function deleteModel(id) {
    parent.layer.confirm("是否将该用户变更记录删除", {
        title: ['删除变更记录操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/UserChangeContent/Delete',	//这是后端接口的url
            data: { id: id },
            success: function (data) {
                if (data) {
                    layer.msg("删除完成");
                    $("#table_list").trigger("reloadGrid");
                }
            },
        });
    }
    );
}

function editModel(id) {
    parent.layer.open({
        title: "编辑",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/UserChangeContent/edit?id=' + id],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/UserChangeContent/GetListWithPager',
        colNames: ['操作', '用户名称', '部门名称', '小组名称', '开始时间', '结束时间', '用户状态', '备注', '备注扩展'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 100, sortable: false, frozen: false },
            { name: 'userName', index: 'userName', width: 100, hidden: common.fieldVisible('UserName') },
            { name: 'departmentName', index: 'departmentName', width: 120, hidden: common.fieldVisible('DepartmentName') },
            { name: 'groupName', index: 'groupName', width: 120, hidden: common.fieldVisible('GroupName') },
            {
                name: 'startTime',
                index: 'startTime',
                width: 140,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('StartTime')
            },
            {
                name: 'endTime',
                index: 'endTime',
                width: 140,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('EndTime')
            },
            { name: 'userState', index: 'userState', width: 120, hidden: common.fieldVisible('UserState') },
            { name: 'remarks', index: 'remarks', width: 400, hidden: common.fieldVisible('Remarks') },
            { name: 'remarksExt', index: 'remarksExt', width: 250, hidden: true },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var rowData = $("#table_list").jqGrid('getRowData', id);

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";
                if (editRight == "'True'") {
                    auditAction += "<a onclick=\"editModel('" + id + "')\" style='color:#337ab7'>编辑</a>";
                }
                if (deleteRight == "'True'") {
                    auditAction += "<a onclick=\"deleteModel('" + id + "')\" style='color:#ed5565; margin-left:15px'>删除</a>";
                }
                auditAction += "</div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });

                var remarks = "";
                remarks = "<div title=\'" + rowData["remarks"] + "'>" + rowData["remarksExt"] + "</div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { remarks: remarks });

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