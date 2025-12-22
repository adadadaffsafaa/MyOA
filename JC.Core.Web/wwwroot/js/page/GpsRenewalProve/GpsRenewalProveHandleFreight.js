var handleRight = $("#HandleRight").val();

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
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#BelongingBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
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

function searchData() {
    var json = {
        CreatorId: $("#CreatorId").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        CarOwner: $("#CarOwner").val(),
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ProveNumber: $("#ProveNumber").val(),
        FreightHandleState: $("#FreightHandleState").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//处理操作方法
function handleModel(id, carNum) {
    //创建自定义弹窗HTML
    var html = '<div style="padding: 20px;">' +
        '<div style="margin-bottom: 15px;">' +
        '<label style="display: block; margin-bottom: 5px;">处理状态：</label>' +
        '<select id="handleFreightState" style="width: 100%; padding: 5px; border: 1px solid #ddd; border-radius: 4px;">' +
        '<option value="已处理" selected>已处理</option>' +
        '<option value="缺资料">缺资料</option>' +
        '</select>' +
        '</div>' +
        '<div style="margin-bottom: 15px;">' +
        '<label style="display: block; margin-bottom: 5px;">备注：</label>' +
        '<textarea id="handleRemarks" style="width: 100%; padding: 5px; border: 1px solid #ddd; border-radius: 4px; min-height: 80px; resize: vertical;" placeholder="当选择缺资料时，备注为必填项"></textarea>' +
        '</div>' +
        '</div>';

    //弹窗提示信息框
    var layerIndex = parent.layer.open({
        type: 1,
        title: ['处理操作', 'font-size:11px;background:#62A1DD'],
        area: ['450px', '380px'],
        content: html,
        btn: ['确认', '取消'],
        yes: function (index) {
            // 从弹窗DOM中获取值，使用parent.$在父窗口中查找
            var freightHandleState = parent.$('#handleFreightState').val();
            var remarks = parent.$('#handleRemarks').val() || '';

            //验证：当选择缺资料时，备注必填
            if (freightHandleState === '缺资料' && (!remarks || remarks.trim() === '')) {
                layer.msg("选择缺资料时，备注为必填项", { icon: 2 });
                return false; // 返回false阻止弹窗关闭
            }

            parent.layer.close(index);
            $('#loading').show();
            layer.msg("正在处理中...");
            $.ajax({
                type: 'POST',
                url: '/GpsRenewalProve/HandleGpsRenewalProveFreightData',	//这是后端接口的url
                data: {
                    id: id,
                    freightHandleState: freightHandleState,
                    freightHandleRemarks: remarks || '' // 确保备注不为undefined
                },
                dataType: 'json',
                success: function (res) {
                    $('#loading').hide();
                    if (res) {
                        layer.msg("处理完成");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        layer.msg("处理失败");
                        return false;
                    }
                }
            });
        },
        btn2: function (index) {
            parent.layer.close(index);
        },
        success: function (layero, index) {
            //监听下拉框变化，控制备注必填
            parent.$('#handleFreightState').on('change', function () {
                var state = parent.$(this).val();
                var remarksInput = parent.$('#handleRemarks');
                if (state === '缺资料') {
                    remarksInput.attr('required', 'required');
                    remarksInput.css('border-color', '#f56c6c');
                } else {
                    remarksInput.removeAttr('required');
                    remarksInput.css('border-color', '#ddd');
                }
            });
        }
    });
}

//批量处理操作方法
$("#BatchHandle").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/IsVerifyGpsRenewalProve',	//这是后端接口的url
            data: { ids: idsArray, operateType: "处理" },
            dataType: 'json',
            success: function (res) {
                if (res.success) {
                    //创建自定义弹窗HTML
                    var html = '<div style="padding: 20px;">' +
                        '<div style="margin-bottom: 15px;">' +
                        '<label style="display: block; margin-bottom: 5px;">处理状态：</label>' +
                        '<select id="batchHandleFreightState" style="width: 100%; padding: 5px; border: 1px solid #ddd; border-radius: 4px;">' +
                        '<option value="已处理" selected>已处理</option>' +
                        '<option value="缺资料">缺资料</option>' +
                        '</select>' +
                        '</div>' +
                        '<div style="margin-bottom: 15px;">' +
                        '<label style="display: block; margin-bottom: 5px;">备注：</label>' +
                        '<textarea id="batchHandleRemarks" style="width: 100%; padding: 5px; border: 1px solid #ddd; border-radius: 4px; min-height: 80px; resize: vertical;" placeholder="当选择缺资料时，备注为必填项"></textarea>' +
                        '</div>' +
                        '</div>';

                    parent.layer.open({
                        type: 1,
                        title: ['批量处理操作', 'font-size:11px;background:#62A1DD'],
                        area: ['450px', '380px'],
                        content: html,
                        btn: ['确认', '取消'],
                        yes: function (index) {
                            // 从弹窗DOM中获取值，使用parent.$在父窗口中查找
                            var freightHandleState = parent.$('#batchHandleFreightState').val();
                            var remarks = parent.$('#batchHandleRemarks').val() || '';

                            //验证：当选择缺资料时，备注必填
                            if (freightHandleState === '缺资料' && (!remarks || remarks.trim() === '')) {
                                layer.msg("选择缺资料时，备注为必填项", { icon: 2 });
                                return false; // 返回false阻止弹窗关闭
                            }

                            parent.layer.close(index);
                            $('#loading').show();
                            layer.msg("正在处理中...");
                            $.ajax({
                                type: 'POST',
                                url: '/GpsRenewalProve/HandleGpsRenewalProveFreightData',	//这是后端接口的url
                                data: {
                                    idArray: idsArray,
                                    freightHandleState: freightHandleState,
                                    freightHandleRemarks: remarks || '' // 确保备注不为undefined
                                },
                                dataType: 'json',
                                success: function (res) {
                                    $('#loading').hide();
                                    if (res) {
                                        layer.msg("处理完成");
                                        $("#table_list").trigger("reloadGrid");
                                    } else {
                                        layer.msg("处理失败");
                                        return false;
                                    }
                                }
                            });
                        },
                        btn2: function (index) {
                            parent.layer.close(index);
                        },
                        success: function (layero, index) {
                            //监听下拉框变化，控制备注必填
                            parent.$('#batchHandleFreightState').on('change', function () {
                                var state = parent.$(this).val();
                                var remarksInput = parent.$('#batchHandleRemarks');
                                if (state === '缺资料') {
                                    remarksInput.attr('required', 'required');
                                    remarksInput.css('border-color', '#f56c6c');
                                } else {
                                    remarksInput.removeAttr('required');
                                    remarksInput.css('border-color', '#ddd');
                                }
                            });
                        }
                    });
                } else {
                    layer.msg(res.message);
                }
            }
        });
    } else {
        parent.layer.alert("请选择要处理的数据");
    }
});

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/GpsRenewalProve/GpsRenewalProveHandleFreightDataList',
        colNames: ['操作', '货运处理状态', '证明编号', '车牌号', '服务有效期开始时间', '服务有效期结束时间', '卫星定位装置模式', '车载号', '业主/车主', '所属业务员', '下单业务员', '下单时间'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 100, frozen: false, sortable: false },
            { name: 'freightHandleState', index: 'freightHandleState', width: 120, hidden: common.fieldVisible('FreightHandleState') },
            { name: 'proveNumber', index: 'proveNumber', width: 100, hidden: common.fieldVisible('ProveNumber') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            {
                name: 'serveValidStartDate',
                index: 'serveValidStartDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidStartDate')
            },
            {
                name: 'serveValidLastDate',
                index: 'serveValidLastDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidLastDate')
            },
            { name: 'gpsDeviceMode', index: 'gpsDeviceMode', width: 140, hidden: common.fieldVisible('GpsDeviceMode') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'carOwner', index: 'carOwner', width: 200, hidden: common.fieldVisible('CarOwner') }, { name: 'belongingBusiness', index: 'belongingBusiness', width: 100, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'creator', index: 'creator', width: 100, hidden: common.fieldVisible('Creator') },
            { name: 'createDateTime', index: 'createDateTime', width: 150, hidden: common.fieldVisible('CreateDateTime') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var freightHandleState = allRowsInGrid[i].freightHandleState;
                var carNum = allRowsInGrid[i].carNum;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                if (handleRight == "'True'" && freightHandleState == "待处理") {
                    auditAction += "<a onclick=\"handleModel('" + dataIDs[i] + "','" + carNum + "')\" style='color:#337ab7'>处理</a>";
                }

                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
            }
        },
        // 设置默认查询参数，默认显示"待处理"状态的数据
        postData: {
            FreightHandleState: "待处理"
        }
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");

    // 页面加载时默认显示"待处理"状态的数据
    // 设置默认查询条件并触发搜索
    $("#FreightHandleState").val("待处理");
    // 延迟执行搜索，确保表格已初始化完成
    setTimeout(function () {
        searchData();
    }, 100);
});
