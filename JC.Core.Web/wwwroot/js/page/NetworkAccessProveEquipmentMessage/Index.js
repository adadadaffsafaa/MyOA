var addEquipmentRight = $("#AddEquipmentRight").val();
var editEquipmentRight = $("#EditEquipmentRight").val();
var deleteEquipmentRight = $("#DeleteEquipmentRight").val(); 

$("#btnAdd").click(function () {
    if (addEquipmentRight == "'True'") {
        parent.layer.open({
            title: "添加设备信息",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/NetworkAccessProveEquipmentMessage/AddEquipment'],
            area: ['60%', '55%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("没有操作权限");
    }
});


function editModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "修改设备信息",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/NetworkAccessProveEquipmentMessage/EditEquipment?id=' + id],
            area: ['60%', '55%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要修改的数据");
    }
}

function deleteModel(id) {
    if (id != null) {
        //弹窗提示信息框
        parent.layer.confirm("是否要删除该条数据", {
            title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/NetworkAccessProveEquipmentMessage/DeleteEquipment?id=' + id,	//这是后端接口的url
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
    } else {
        parent.layer.alert("请选择要删除的数据");
    }
}
function searchData() {
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        EquipmentName: $("#EquipmentName").val(),
        EquipmentModel: $("#EquipmentModel").val(),
        Manufacturer: $("#Manufacturer").val(),
    };
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/NetworkAccessProveEquipmentMessage/GetListWithPager',
        colNames: ['操作', '设备名称', '设备型号', '生产厂家', '批次', '卫星定位模块型号', '卫星定位装置模式', '创建人', '修改人'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 200, frozen: false, sortable: false },
            { name: 'equipmentName', index: 'equipmentName', width: 200, hidden: common.fieldVisible('EquipmentName') },
            { name: 'equipmentModel', index: 'equipmentModel', width: 200, hidden: common.fieldVisible('EquipmentModel') },
            { name: 'manufacturer', index: 'manufacturer', width: 280, hidden: common.fieldVisible('Manufacturer') },
            { name: 'batch', index: 'batch', width: 120, hidden: common.fieldVisible('Batch') },
            { name: 'gpsDeviceType', index: 'gpsDeviceType', width: 150, hidden: common.fieldVisible('GpsDeviceType') },
            { name: 'gpsDeviceMode', index: 'gpsDeviceMode', width: 150, hidden: common.fieldVisible('GpsDeviceMode') },
            { name: 'creator', index: 'creator', width: 120, hidden: common.fieldVisible('Creator') },
            { name: 'updater', index: 'updater', width: 120, hidden: common.fieldVisible('Updater') },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');

            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (editEquipmentRight == "'True'") {
                    auditAction += "<a onclick=\"editModel('" + id + "')\" style='color:#337ab7'>修改</a>";
                }
                if (deleteEquipmentRight == "'True'") {
                    auditAction += "<a onclick=\"deleteModel('" + id + "')\" style='color:#337ab7;margin-left:15px''>删除</a>";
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