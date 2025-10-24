$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});


$('#BelongingBusiness').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#BelongingBusiness").on("change", function (e) {
    var BelongingBusiness = $(this).val();
    if (BelongingBusiness != "" && BelongingBusiness != null) {
        $("#BelongingBusinessName").val($("#BelongingBusiness").select2("data")[0].text);
        $("#BelongingBusinessId").val($("#BelongingBusiness").select2("data")[0].id);
    } else {
        $("#BelongingBusinessName").val("");
        $("#BelongingBusinesssId").val("");
    }
});

//复选框功能,实现全选或者全不选
$("#all").click(function (e) {
    const single = document.getElementsByName("ic");
    single.forEach(item => (item.checked = this.checked));
})

$(document).ready(function () {
    //将旧的本地数组清除
    localStorage.removeItem("GpsRenewalProveAddData");

    const idArrayStr = $("#IdArrayStr").val();
    const gpsRenewalProveAddData = GetGpsRenewalProveDataArray(idArrayStr);

    //将数组存储在本地
    localStorage.setItem("GpsRenewalProveAddData", JSON.stringify(gpsRenewalProveAddData));

    const str = GetStr(gpsRenewalProveAddData);
    //赋予点击事件监听器
    ConferredClick();
    //将创建好的内容放入tbody标签内
    $("#J_TbData").html(str);

});

//查询过滤
$("#btnSearch").click(function (e) {
    //获取本地的数组
    gpsRenewalProveAddData = JSON.parse(localStorage.getItem("GpsRenewalProveAddData"));
    //过滤掉查询条件后的车辆信息数组
    let selectArray = [];

    selectArray = gpsRenewalProveAddData;
    //清除表格数据
    $("#J_TbData").remove();
    $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

    const carNum = $("#CarNum").val();
    const terminalID = $("#TerminalID").val();

    if (carNum != "") { //有查询车牌号码时，返回模糊等于车牌号码的对象
        selectArray = selectArray.filter(function (item) {
            //判断车牌是否为空，车牌为空的话会导致match（模糊查询）报错
            return item.CarNum != null && item.CarNum.match(carNum) != null
        });
    }

    if (terminalID != "") { //有查询车载号时，返回模糊等于车载号码的对象
        selectArray = selectArray.filter(function (item) {
            //判断车载是否为空，车载为空的话会导致match（模糊查询）报错
            return item.TerminalID != null && item.TerminalID.match(terminalID) != null
        });
    }

    //调用生成表单的方法，参数为车辆信息数组
    const str = GetStr(selectArray);
    //赋予点击事件监听器
    ConferredClick();
    //将创建好的内容放入tbody标签内
    $("#J_TbData").html(str);
});

//批量查询，获取批量查询条件以及动态生成查询后的数据表格
$("#BatchSelect").click(function (e) {
    //获取本地的数组
    gpsRenewalProveAddData = JSON.parse(localStorage.getItem("GpsRenewalProveAddData"));
    layer.open({
        title: "批量查询车牌号",
        type: 2,
        area: ['40%', '85%'],
        content: ['/GpsRenewalProve/BatchQuery'],
        btn: ['查询', '返回'],
        yes: function (index) {
            //当点击‘确定’按钮的时候，获取弹出层返回的值
            const res = window["layui-layer-iframe" + index].callbackdata();
            const field = res["Field"];
            const separator = res["Separator"];
            var content = res["Content"];
            //去掉空格,换行，tab键，标点符号
            content = content.replace(/[\s\.,\/#!$%\^&\*;:{}=\-_`~\[\]\\\|！@￥+?><"'|【】；’、。，《》？——！@=·~``……：”‘]/g, '');

            //最后关闭弹出层
            layer.close(index);

            //清除表格数据
            $("#J_TbData").remove();
            $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

            //过滤掉批量查询条件后的车辆信息数组
            let allSelectArray = [];
            if (field == "车牌") {
                // 将车牌号按分隔符分割出车牌数组
                let contentArray = content.split(separator).map(item => separator + item);

                // 对车牌号码进行过滤
                allSelectArray = gpsRenewalProveAddData.filter(a => {
                    if (a.CarNum != null && contentArray.includes(a.CarNum)) {
                        return true;
                    }
                    return false;
                });
            }
            else if (field == "车载") {
                const result = [];
                for (let i = 0; i < content.length; i += separator) {
                    result.push(content.substr(i, separator));
                }

                // 对车载号进行过滤
                allSelectArray = gpsRenewalProveAddData.filter(a => {
                    if (a.TerminalID != null && result.includes(a.TerminalID)) {
                        return true;
                    }
                    return false;
                });
            }
            //调用生成表单的方法，参数为车辆信息数组
            const str = GetStr(allSelectArray);
            //赋予点击事件监听器
            ConferredClick();
            //将创建好的内容放入tbody标签内
            $("#J_TbData").html(str);
        }
    });
});

//编辑操作，获取编辑后的数据以及动态生成查询后的数据表格,将可以编辑的字段数据传入页面展示
function Edit(id) {
    //获取本地的数组
    gpsRenewalProveAddData = JSON.parse(localStorage.getItem("GpsRenewalProveAddData"));

    //获取选中的数据
    data = gpsRenewalProveAddData.find(function (e) { return e.Id === id })

    layer.open({
        title: "修改GPS入网证明信息",
        type: 2,
        area: ['90%', '90%'],
        content: ['/GpsRenewalProve/EditGPSRenewalPage?CarNum=' + data.CarNum + "&TerminalID=" + data.TerminalID + "&IsPrintedStr=" + data.IsPrintedStr + "&IsFreightStr=" + data.IsFreightStr + "&Money=" + data.Money + "&EquipmentName=" + data.EquipmentName + "&NetworkAccessDate=" + data.NetworkAccessDate + "&CarOwner=" + data.CarOwner + "&VehicleTerminalModel=" + data.VehicleTerminalModel + "&ProduceFactory=" + data.ProduceFactory + "&AnnouncementBatch=" + data.AnnouncementBatch + "&LicensePlateColor=" + data.LicensePlateColor + "&GpsDeviceMode=" + data.GpsDeviceMode + "&LastOnlineDate=" + data.LastOnlineDate + "&ServeValidStartDate=" + data.ServeValidStartDate + "&ServeValidLastDate=" + data.ServeValidLastDate + "&ProveRemarks=" + data.ProveRemarks + "&Remarks=" + data.Remarks],
        btn: ['保存', '返回'],
        yes: function (index) {
            //当点击‘确定’按钮的时候，获取弹出层返回的值
            const res = window["layui-layer-iframe" + index].callbackdata();
            gpsRenewalProveAddData.forEach(function (item) {
                if (item.Id != null && item.Id == id) {
                    item.IsPrintedStr = res["IsPrintedStr"];
                    item.IsFreightStr = res["IsFreightStr"];
                    item.Money = res["Money"];
                    item.CarOwner = res["CarOwner"];
                    item.VehicleTerminalModel = res["VehicleTerminalModel"];
                    item.ProduceFactory = res["ProduceFactory"];
                    item.AnnouncementBatch = res["AnnouncementBatch"];
                    item.LicensePlateColor = res["LicensePlateColor"];
                    item.GpsDeviceMode = res["GpsDeviceMode"];
                    item.LastOnlineDate = res["LastOnlineDate"];
                    item.ServeValidStartDate = res["ServeValidStartDate"];
                    item.ServeValidLastDate = res["ServeValidLastDate"];
                    item.ProveRemarks = res["ProveRemarks"];
                    item.Remarks = res["Remarks"];
                }
            })

            //最后关闭弹出层
            layer.close(index);

            //清除表格数据
            $("#J_TbData").remove();
            $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

            //将旧的本地数组清除
            localStorage.removeItem("GpsRenewalProveAddData");
            //重新将数组存储到本地
            localStorage.setItem("GpsRenewalProveAddData", JSON.stringify(gpsRenewalProveAddData));
            //调用生成表单的方法，参数为车辆信息数组
            const str = GetStr(gpsRenewalProveAddData);
            layer.msg("编辑完成");
            //赋予点击事件监听器
            ConferredClick();
            //将创建好的内容放入tbody标签内
            $("#J_TbData").html(str);
        }
    });
}

//批量编辑操作，获取批量编辑后的数据以及动态生成查询后的数据表格,将可以编辑的字段数据传入页面展示
$("#BatchEdit").click(function (e) {
    //获取到复选框
    let idArray = Array.from(document.getElementsByName("ic")).filter(item => item.checked).map(item => item.value.trim());

    //有复选框被选中时才会进入
    if (idArray.length > 0) {
        // 去掉字符串后面的空格
        idArray = idArray.map(item => item.trim());

        //获取本地的数组
        gpsRenewalProveAddData = JSON.parse(localStorage.getItem("GpsRenewalProveAddData"));

        // 使用filter方法过滤符合idArray的项
        // 使用map方法提取'name'字段的值到新数组
        const carNumArray = gpsRenewalProveAddData.filter(item => idArray.includes(item.Id)).map(item => item.CarNum);

        // 使用join方法将新数组的元素拼接成一个字符串，用逗号分隔
        const carNumArrayString = carNumArray.join(', ');

        showRemarks = "此次批量操作了" + carNumArray.length + "辆车；【" + carNumArrayString + "】";
        layer.open({
            title: "批量编辑",
            type: 2,
            area: ['90%', '90%'],
            content: ['/GpsRenewalProve/BatchEditGPSRenewalPage?ShowRemarks=' + showRemarks],
            btn: ['保存', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                const res = window["layui-layer-iframe" + index].callbackdata();

                if (res["IsPrintedStr"] == "" && res["IsFreightStr"] == "" && res["Money"] == "" && res["CarOwner"] == "" && res["LastOnlineDate"] == "" && res["ServeValidStartDate"] == "" && res["ServeValidLastDate"] == "" && res["VehicleTerminalModel"] == "" && res["ProveRemarks"] == "" && res["Remarks"] == "" && res["LicensePlateColor"] == "" && res["GpsDeviceMode"] == "") {
                    layer.msg("不能全都为空");
                    return false;
                } else {
                    gpsRenewalProveAddData.forEach(function (item) {
                        if (item.Id != null && idArray.indexOf(item.Id) !== -1) {
                            if (res["IsPrintedStr"] != "") {
                                item.IsPrintedStr = res["IsPrintedStr"];
                            }
                            if (res["IsFreightStr"] != "") {
                                item.IsFreightStr = res["IsFreightStr"];
                            }
                            if (res["Money"] != "") {
                                item.Money = res["Money"];
                            }
                            if (res["CarOwner"] != "") {
                                item.CarOwner = res["CarOwner"];
                            }
                            if (res["LastOnlineDate"] != "") {
                                item.LastOnlineDate = res["LastOnlineDate"];
                            }
                            if (res["ServeValidStartDate"] != "") {
                                item.ServeValidStartDate = res["ServeValidStartDate"];
                            }
                            if (res["ServeValidLastDate"] != "") {
                                item.ServeValidLastDate = res["ServeValidLastDate"];
                            }
                            if (res["VehicleTerminalModel"] != "") {
                                item.VehicleTerminalModel = res["VehicleTerminalModel"];
                                item.ProduceFactory = res["ProduceFactory"];
                                item.AnnouncementBatch = res["AnnouncementBatch"];
                            }
                            if (res["ProveRemarks"] != "") {
                                item.ProveRemarks = res["ProveRemarks"];
                            }
                            if (res["Remarks"] != "") {
                                item.Remarks = res["Remarks"];
                            }
                            if (res["LicensePlateColor"] != "") {
                                item.LicensePlateColor = res["LicensePlateColor"];
                            }
                            if (res["GpsDeviceMode"] != "") {
                                item.GpsDeviceMode = res["GpsDeviceMode"];
                            }
                        }
                    })
                }

                //最后关闭弹出层
                layer.close(index);

                //清除表格数据
                $("#J_TbData").remove();
                $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

                //将旧的本地数组清除
                localStorage.removeItem("GpsRenewalProveAddData");
                //重新将数组存储到本地
                localStorage.setItem("GpsRenewalProveAddData", JSON.stringify(gpsRenewalProveAddData));
                //调用生成表单的方法，参数为车辆信息数组
                const str = GetStr(gpsRenewalProveAddData);
                layer.msg("编辑完成");
                //赋予点击事件监听器
                ConferredClick();
                //将创建好的内容放入tbody标签内
                $("#J_TbData").html(str);
            }
        });
    } else {
        layer.msg("请选择你要编辑的数据");
    }
});

//删除操作方法
function Del(id) {
    //获取本地的数组
    gpsRenewalProveAddData = JSON.parse(localStorage.getItem("GpsRenewalProveAddData"));

    //循环数组查出与需要删除的id相同的车辆在数组的坐标
    for (let i = 0; i < gpsRenewalProveAddData.length; i++) {
        if (gpsRenewalProveAddData[i].Id == id) {
            //弹窗提示信息框
            parent.layer.confirm("是否删除车牌号为" + gpsRenewalProveAddData[i].CarNum + "的数据", {
                title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                area: ['400px', '200px'],
                btn: ['确认', '取消']
            }, function (index) {
                parent.layer.close(index);
                //将数组上该坐标的数据删除，1为删除的数量
                gpsRenewalProveAddData.splice(i, 1)
                //将旧的本地数组清除
                localStorage.removeItem("GpsRenewalProveAddData");
                //重新将数组存储到本地
                localStorage.setItem("GpsRenewalProveAddData", JSON.stringify(gpsRenewalProveAddData));
                //调用生成表单的方法，参数为车辆信息数组
                const str = GetStr(gpsRenewalProveAddData);
                layer.msg("删除完成");
                //赋予点击事件监听器
                ConferredClick();
                //将创建好的内容放入tbody标签内
                $("#J_TbData").html(str);
            });
            break;
        }
    }
}

//确认下单操作
$("#BatchPlaceAnOrder").click(function (e) {
    parent.layer.confirm("是否提交数据", {
        title: ['下单操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $('#loading').show();
        layer.msg("正在下单中...");
        //获取本地的数组
        gpsRenewalProveAddData = JSON.parse(localStorage.getItem("GpsRenewalProveAddData"));

        isFinite = true;

        // 使用 forEach 遍历数组并检查字段是否为空
        gpsRenewalProveAddData.forEach((item, index) => {
            if (common.isEmpty(item.IsPrintedStr)) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，是否打印实体证明不能为空");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if (common.isEmpty(item.IsFreightStr)) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，是否更改货运时间不能为空");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if (common.isEmpty(item.Money)) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，金额不能为空");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if (item.Money < 100) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，金额不能小于100");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if ((item.Money.toString().split('.')[1] || '').length > 2) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，金额不能大于两位小数");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if (common.isEmpty(item.ServeValidStartDate)) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，服务有效期开始时间为空");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if (common.isEmpty(item.ServeValidLastDate)) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，服务有效期结束时间不能为空");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if (item.ServeValidStartDate >= item.ServeValidLastDate ) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，服务有效期开始时间不能大于等于服务有效期结束时间");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if (common.isEmpty(item.VehicleTerminalModel)) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，车载终端型号不能为空");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
            if (common.isEmpty(item.GpsDeviceMode)) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌号为" + item.CarNum + "的数据，卫星定位装置模式不能为空");
                $('#loading').hide();
                isFinite = false;
                return false; // 提前结束循环
            }
        });

        var belongingBusiness = $("#BelongingBusinessName").val();
        var belongingBusinessId = $("#BelongingBusinessId").val();

        if (common.isEmpty(belongingBusiness)) {
            layer.msg("请选择所属业务员");
            isFinite = false;
            return false;
        }

        if (isFinite) {
            $.ajax({
                type: 'POST',
                url: '/GpsRenewalProve/GpsRenewalProvePlaceAnOrder',	//这是后端接口的url
                data: { gpsRenewalProveAddData: JSON.stringify(gpsRenewalProveAddData), belongingBusiness: belongingBusiness, belongingBusinessId: belongingBusinessId },
                dataType: 'json',
                success: function (res) {
                    $('#loading').hide();
                    if (res) {
                        parent.layer.closeAll();
                    }
                    else {
                        layer.msg("下单失败");
                    }
                }
            });
        }
    });
})

//返回查询的Gps入网证明数据数组
function GetGpsRenewalProveDataArray(idArrayStr) {
    let gpsRenewalProveAddData = [];
    $.ajax({
        type: 'POST',
        url: "/GpsRenewalProve/GetGpsRenewalProveCarDataList",	//这是后端接口的url
        dataType: 'json',
        traditional: true,
        data: { idArrayStr: idArrayStr },
        async: false,
        success: function (res) {
            res.forEach(element => {
                let obj = Object.create(null);
                obj.Id = element.id;
                obj.NextTimePayDate = element.nextTimePayDate;
                obj.CarNum = element.carNum;
                obj.TerminalID = element.terminalID;
                obj.IsPrintedStr = element.isPrintedStr;
                obj.IsFreightStr = element.isFreightStr;
                obj.Money = element.money;
                obj.EquipmentName = element.equipmentName;
                //对入网时间进行格式化只保留年月日
                let networkAccessDate = '';
                if (element.networkAccessDate != null) {
                    networkAccessDate = "'" + element.networkAccessDate + "'";
                    networkAccessDate = /\d{4}-\d{1,2}-\d{1,2}/g.exec(networkAccessDate)[0];
                }
                obj.NetworkAccessDate = networkAccessDate;

                obj.CarOwner = element.carOwner;
                obj.VehicleTerminalModel = element.vehicleTerminalModel;
                obj.ProduceFactory = element.produceFactory;
                obj.AnnouncementBatch = element.announcementBatch;
                obj.LicensePlateColor = element.licensePlateColor;
                obj.GpsDeviceMode = element.gpsDeviceMode;
                obj.LastOnlineDate = element.lastOnlineDate;

                //对服务有效期开始时间进行格式化只保留年月日
                let serveValidStartDate = '';
                if (element.serveValidStartDate != null) {
                    serveValidStartDate = "'" + element.serveValidStartDate + "'";
                    serveValidStartDate = /\d{4}-\d{1,2}-\d{1,2}/g.exec(serveValidStartDate)[0];
                }
                obj.ServeValidStartDate = serveValidStartDate;

                //对服务有效期结束时间进行格式化只保留年月日
                let serveValidLastDate = '';
                if (element.serveValidLastDate != null) {
                    serveValidLastDate = "'" + element.serveValidLastDate + "'";
                    serveValidLastDate = /\d{4}-\d{1,2}-\d{1,2}/g.exec(serveValidLastDate)[0];
                }
                obj.ServeValidLastDate = serveValidLastDate;
                obj.ProveRemarks = element.proveRemarks;
                obj.Remarks = element.remarks;
                gpsRenewalProveAddData.push(obj);
            });
        },
    });
    return gpsRenewalProveAddData;
}

//返回动态生成的表单
function GetStr(gpsRenewalProveAddData) {
    //动态生成表单
    let str = ""
    let sum = 1;
    gpsRenewalProveAddData.forEach(function (a) {
        str += "<tr >";
        str += " <td style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><input name='ic'  type='checkbox' style='margin-left:15px' value='" + a.Id + " '></td>";
        str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5'>" + sum + "</td>";
        str += " <td  style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><a name='btn_del' style=' width: 40px;color: #2300ff;margin-left:25px' onclick=Del('" + a.Id + "')>删除</a><a name='btn_modify' style=' width: 40px;color: #2300ff;margin-left:20px' onclick=Edit('" + a.Id + "')>修改</a></td>";
        for (let key in a) {
            //将null变成空白，不要转为" "否则在后端将json转为集合时会报错
            a[key] = (a[key] == "null" || a[key] == null) ? "" : a[key];
            if (key == "CarNum" || key == "TerminalID" || key == "IsPrintedStr" || key == "IsFreightStr" || key == "Money" || key == "EquipmentName" || key == "NetworkAccessDate" || key == "CarOwner" || key == "VehicleTerminalModel" || key == "ProduceFactory" || key == "AnnouncementBatch" || key == "LicensePlateColor" || key == "GpsDeviceMode" || key == "LastOnlineDate" || key == "ServeValidStartDate" || key == "ServeValidLastDate" || key == "ProveRemarks" || key == "Remarks") {
                str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '>" + a[key] + "</td>";
            }
        }
        str += "</tr>";
        sum += 1;
    })

    return str;
}

//赋予点击事件监听器
function ConferredClick() {
    // 为每一行添加点击事件监听器
    $("#J_TbData").on("click", "tr", function (e) {
        // 查找被点击行内的复选框
        const checkbox = $(this).find("input[name='ic']");

        // 切换复选框的选中状态
        checkbox.prop("checked", !checkbox.prop("checked"));
    });
}
