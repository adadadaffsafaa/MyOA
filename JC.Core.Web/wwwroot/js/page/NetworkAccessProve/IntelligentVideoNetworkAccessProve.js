$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

//复选框功能,实现全选或者全不选
$("#all").click(function (e) {
    const single = document.getElementsByName("ic");
    single.forEach(item => (item.checked = this.checked));
})

$(document).ready(function () {
    //将旧的本地数组清除
    localStorage.removeItem("IntelligentVideoNetworkAccessProveData");

    const idArrayStr = $("#IdArrayStr").val();
    const intelligentVideoNetworkAccessProveData = GetIntelligentVideoNetworkAccessProveDataArray(idArrayStr);

    //将数组存储在本地
    localStorage.setItem("IntelligentVideoNetworkAccessProveData", JSON.stringify(intelligentVideoNetworkAccessProveData));

    const str = GetStr(intelligentVideoNetworkAccessProveData);

    //将创建好的内容放入tbody标签内
    $("#J_TbData").html(str);
    
});

//查询过滤
$("#btnSearch").click(function (e) {
    //获取本地的数组
    intelligentVideoNetworkAccessProveData = JSON.parse(localStorage.getItem("IntelligentVideoNetworkAccessProveData"));
    //过滤掉查询条件后的车辆信息数组
    let selectArray = [];

    selectArray = intelligentVideoNetworkAccessProveData;
    //清除表格数据
    $("#J_TbData").remove();
    $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

    const carNum = $("#CarNum").val();
    const terminalID = $("#TerminalID").val();
    const frameNumber = $("#FrameNumber").val();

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

    if (frameNumber != "") { //有查询车架号时，返回模糊等于车载号码的对象
        selectArray = selectArray.filter(function (item) {
            //判断车架是否为空，车架为空的话会导致match（模糊查询）报错
            return item.FrameNumber != null && item.FrameNumber.match(frameNumber) != null
        });
    }

    //调用生成表单的方法，参数为车辆信息数组
    const str = GetStr(selectArray);

    //将创建好的内容放入tbody标签内
    $("#J_TbData").html(str);
});

//批量查询，获取批量查询条件以及动态生成查询后的数据表格
$("#BatchSelect").click(function (e) {
    //获取本地的数组
    intelligentVideoNetworkAccessProveData = JSON.parse(localStorage.getItem("IntelligentVideoNetworkAccessProveData"));
    layer.open({
        title: "批量查询车牌号",
        type: 2,
        area: ['40%', '85%'],
        content: ['/NetworkAccessProve/BatchQuery'],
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
                allSelectArray = intelligentVideoNetworkAccessProveData.filter(a => {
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
                allSelectArray = intelligentVideoNetworkAccessProveData.filter(a => {
                    if (a.TerminalID != null && result.includes(a.TerminalID)) {
                        return true;
                    }
                    return false;
                });
            }
            //调用生成表单的方法，参数为车辆信息数组
            const str = GetStr(allSelectArray);
            //将创建好的内容放入tbody标签内
            $("#J_TbData").html(str);
        }
    });
});

//编辑操作，获取编辑后的数据以及动态生成查询后的数据表格,将可以编辑的字段数据传入页面展示
function Edit(id) {
    //获取本地的数组
    intelligentVideoNetworkAccessProveData = JSON.parse(localStorage.getItem("IntelligentVideoNetworkAccessProveData"));

    //获取选中的数据
    data = intelligentVideoNetworkAccessProveData.find(function (e) { return e.Id === id })

    layer.open({
        title: "修改GPS入网证明信息",
        type: 2,
        area: ['90%', '90%'],
        content: ['/NetworkAccessProve/EditIntelligentVideoPage?CarNum=' + data.CarNum + "&IsPrintedStr=" + data.IsPrintedStr + "&LicensePlateColor=" + data.LicensePlateColor + "&NetworkAccessType=" + data.NetworkAccessType + "&InstallPosition=" + data.InstallPosition + "&ComplyWithSuBiao=" + data.ComplyWithSuBiao + "&InstallTest=" + data.InstallTest + "&BelongingBusiness=" + data.BelongingBusiness + "&BelongingBusinessId=" + data.BelongingBusinessId + "&TerminalID=" + data.TerminalID + "&FrameNumber=" + data.FrameNumber + "&EquipmentName=" + data.EquipmentName + "&NetworkAccessDate=" + data.NetworkAccessDate + "&CarOwner=" + data.CarOwner + "&Contacts=" + data.Contacts + "&ContactPhone=" + data.ContactPhone + "&MonitoringDeviceModel=" + data.MonitoringDeviceModel + "&Manufacturer=" + data.Manufacturer + "&AnnouncementBatch=" + data.AnnouncementBatch + "&CameraNum=" + data.CameraNum + "&Remarks=" + data.Remarks],
        btn: ['保存', '返回'],
        yes: function (index) {
            //当点击‘确定’按钮的时候，获取弹出层返回的值
            const res = window["layui-layer-iframe" + index].callbackdata();
            intelligentVideoNetworkAccessProveData.forEach(function (item) {
                if (item.Id != null && item.Id == id) {
                    item.NetworkAccessDate = res["NetworkAccessDate"];
                    item.BelongingBusinessId = res["BelongingBusinessId"];
                    item.BelongingBusiness = res["BelongingBusiness"];
                    item.FrameNumber = res["FrameNumber"];
                    item.EquipmentName = res["EquipmentName"];
                    item.CarOwner = res["CarOwner"];
                    item.Contacts = res["Contacts"];
                    item.ContactPhone = res["ContactPhone"];
                    item.MonitoringDeviceModel = res["MonitoringDeviceModel"];
                    item.Manufacturer = res["Manufacturer"];
                    item.AnnouncementBatch = res["AnnouncementBatch"];
                    item.CameraNum = res["CameraNum"];
                    item.Remarks = res["Remarks"];
                    item.InstallTest = res["InstallTest"];
                    item.ComplyWithSuBiao = res["ComplyWithSuBiao"];
                    item.InstallPosition = res["InstallPosition"];
                    item.NetworkAccessType = res["NetworkAccessType"];
                    item.IsPrintedStr = res["IsPrintedStr"];
                    item.LicensePlateColor = res["LicensePlateColor"];
                }
            })

            //最后关闭弹出层
            layer.close(index);

            //清除表格数据
            $("#J_TbData").remove();
            $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

            //将旧的本地数组清除
            localStorage.removeItem("IntelligentVideoNetworkAccessProveData");
            //重新将数组存储到本地
            localStorage.setItem("IntelligentVideoNetworkAccessProveData", JSON.stringify(intelligentVideoNetworkAccessProveData));
            //调用生成表单的方法，参数为车辆信息数组
            const str = GetStr(intelligentVideoNetworkAccessProveData);
            layer.msg("编辑完成");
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
        intelligentVideoNetworkAccessProveData = JSON.parse(localStorage.getItem("IntelligentVideoNetworkAccessProveData"));

        // 使用map方法提取'name'字段的值到新数组
        const carNumArray = intelligentVideoNetworkAccessProveData.filter(item => idArray.includes(item.Id)).map(item => item.CarNum);

        // 使用join方法将新数组的元素拼接成一个字符串，用逗号分隔
        const carNumArrayString = carNumArray.join(', ');

        showRemarks = "此次批量操作了" + carNumArray.length + "辆车；【" + carNumArrayString + "】";
        layer.open({
            title: "批量编辑",
            type: 2,
            area: ['90%', '90%'],
            content: ['/NetworkAccessProve/BatchEditIntelligentVideoPage?ShowRemarks=' + showRemarks],
            btn: ['保存', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                const res = window["layui-layer-iframe" + index].callbackdata();

                if (res["InstallTest"] == "" && res["ComplyWithSuBiao"] == "" && res["InstallPosition"] == "" && res["NetworkAccessType"] == "" && res["IsPrintedStr"] == "" && res["LicensePlateColor"] == "" && res["NetworkAccessDate"] == "" && res["BelongingBusiness"] == "" && res["CarOwner"] == "" && res["Contacts"] == "" && res["ContactPhone"] == "" && res["MonitoringDeviceModel"] == "" && res["CameraNum"] == "0" && res["Remarks"] == "") {
                    layer.msg("不能全都为空");
                    return false;
                } else {
                    intelligentVideoNetworkAccessProveData.forEach(function (item) {
                        if (item.Id != null && idArray.indexOf(item.Id) !== -1) {
                            if (res["NetworkAccessDate"] != "") {
                                item.NetworkAccessDate = res["NetworkAccessDate"];
                            }
                            if (res["CarOwner"] != "") {
                                item.CarOwner = res["CarOwner"];
                            }
                            if (res["Contacts"] != "") {
                                item.Contacts = res["Contacts"];
                            }
                            if (res["ContactPhone"] != "") {
                                item.ContactPhone = res["ContactPhone"];
                            }
                            if (res["MonitoringDeviceModel"] != "") {
                                item.MonitoringDeviceModel = res["MonitoringDeviceModel"];
                                item.Manufacturer = res["Manufacturer"];
                                item.AnnouncementBatch = res["AnnouncementBatch"];
                            }
                            if (res["BelongingBusiness"] != "") {
                                item.BelongingBusiness = res["BelongingBusiness"];
                                item.BelongingBusinessId = res["BelongingBusinessId"];
                            }
                            if (res["CameraNum"] != "0") {
                                item.CameraNum = res["CameraNum"];
                            }
                            if (res["Remarks"] != "") {
                                item.Remarks = res["Remarks"];
                            }
                            if (res["InstallTest"] != "") {
                                item.InstallTest = res["InstallTest"];
                            }
                            if (res["ComplyWithSuBiao"] != "") {
                                item.ComplyWithSuBiao = res["ComplyWithSuBiao"];
                            }
                            if (res["InstallPosition"] != "") {
                                item.InstallPosition = res["InstallPosition"];
                            }
                            if (res["NetworkAccessType"] != "") {
                                item.NetworkAccessType = res["NetworkAccessType"];
                            }
                            if (res["IsPrintedStr"] != "") {
                                item.IsPrintedStr = res["IsPrintedStr"];
                            }
                            if (res["LicensePlateColor"] != "") {
                                item.LicensePlateColor = res["LicensePlateColor"];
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
                localStorage.removeItem("IntelligentVideoNetworkAccessProveData");
                //重新将数组存储到本地
                localStorage.setItem("IntelligentVideoNetworkAccessProveData", JSON.stringify(intelligentVideoNetworkAccessProveData));
                //调用生成表单的方法，参数为车辆信息数组
                const str = GetStr(intelligentVideoNetworkAccessProveData);
                layer.msg("编辑完成");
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
    intelligentVideoNetworkAccessProveData = JSON.parse(localStorage.getItem("IntelligentVideoNetworkAccessProveData"));

    //循环数组查出与需要删除的id相同的车辆在数组的坐标
    for (let i = 0; i < intelligentVideoNetworkAccessProveData.length; i++) {
        if (intelligentVideoNetworkAccessProveData[i].Id == id) {
            //弹窗提示信息框
            parent.layer.confirm("是否删除车牌号为" + intelligentVideoNetworkAccessProveData[i].CarNum + "的数据", {
                title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                area: ['400px', '200px'],
                btn: ['确认', '取消']
            }, function (index) {
                parent.layer.close(index);
                //将数组上该坐标的数据删除，1为删除的数量
                intelligentVideoNetworkAccessProveData.splice(i, 1)
                //将旧的本地数组清除
                localStorage.removeItem("IntelligentVideoNetworkAccessProveData");
                //重新将数组存储到本地
                localStorage.setItem("IntelligentVideoNetworkAccessProveData", JSON.stringify(intelligentVideoNetworkAccessProveData));
                //调用生成表单的方法，参数为车辆信息数组
                const str = GetStr(intelligentVideoNetworkAccessProveData);
                layer.msg("删除完成");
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
        intelligentVideoNetworkAccessProveData = JSON.parse(localStorage.getItem("IntelligentVideoNetworkAccessProveData"));

        var isFinite = true;

        intelligentVideoNetworkAccessProveData.forEach((item, index) => {
            if (item.BelongingBusiness === null || item.BelongingBusiness === '' || item.BelongingBusiness === undefined) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，所属业务员不能为空");
                $('#loading').hide();
                isFinite = false;
            }
            if (item.LicensePlateColor === null || item.LicensePlateColor === '' || item.LicensePlateColor === undefined) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车牌颜色不能为空");
                $('#loading').hide();
                isFinite = false;
            }
            if (item.NetworkAccessType === null || item.NetworkAccessType === '' || item.NetworkAccessType === undefined) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，是否初始入网不能为空");
                $('#loading').hide();
                isFinite = false;
            }
            if (item.ComplyWithSuBiao === null || item.ComplyWithSuBiao === '' || item.ComplyWithSuBiao === undefined) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，是否符合苏标要求不能为空");
                $('#loading').hide();
                isFinite = false;
            }
            if (item.CarOwner === null || item.CarOwner === '' || item.CarOwner === undefined) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，车主不能为空");
                $('#loading').hide();
                isFinite = false;
            }
            if (item.MonitoringDeviceModel === null || item.MonitoringDeviceModel === '' || item.MonitoringDeviceModel === undefined) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，监控装置型号不能为空");
                $('#loading').hide();
                isFinite = false;
            }
            if (item.InstallPosition === null || item.InstallPosition === '' || item.InstallPosition === undefined) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，摄像头安装位置不能为空");
                $('#loading').hide();
                isFinite = false;
            }
            if (item.InstallTest === null || item.InstallTest === '' || item.InstallTest === undefined) {
                var sum = index + 1;
                layer.msg("第" + sum + "条数据，安装测试不能为空");
                $('#loading').hide();
                isFinite = false;
            }
        });

        if (isFinite == true) {
            $.ajax({
                type: 'POST',
                url: '/NetworkAccessProve/IntelligentVideoNetworkAccessProvePlaceAnOrder',	//这是后端接口的url
                data: { intelligentVideoNetworkAccessProveData: JSON.stringify(intelligentVideoNetworkAccessProveData) },
                dataType: 'json',
                success: function (res) {
                    $('#loading').hide();
                    if (res) {
                        parent.layer.closeAll();
                        $("#table_list").trigger("reloadGrid");
                    }
                    else {
                        layer.msg("下单失败");
                    }
                }
            });
        }
    });
})

//返回查询的智能视频入网证明数据数组
function GetIntelligentVideoNetworkAccessProveDataArray(idArrayStr) {
    let intelligentVideoNetworkAccessProveData = [];
    $.ajax({
        type: 'POST',
        url: "/NetworkAccessProve/GetIntelligentVideoNetworkAccessProveDataList",	//这是后端接口的url
        dataType: 'json',
        traditional: true,
        data: { IdArrayStr: idArrayStr},
        async: false,
        success: function (res) {
            res.forEach(element => {
                let obj = Object.create(null);
                obj.Id = element.id;
                obj.BelongingBusiness = element.belongingBusiness;
                obj.BelongingBusinessId = element.belongingBusinessId;
                obj.IsPrintedStr = element.isPrintedStr;
                obj.CarNum = element.carNum;
                obj.LicensePlateColor = element.licensePlateColor;
                obj.TerminalID = element.terminalID;
                obj.FrameNumber = element.frameNumber;
                obj.EquipmentName = element.equipmentName;
                obj.NetworkAccessType = element.networkAccessType;
                obj.ComplyWithSuBiao = element.complyWithSuBiao;
                //对入网时间进行格式化只保留年月日
                let networkAccessDate = '';
                if (element.networkAccessDate != null) {
                    networkAccessDate = "'" + element.networkAccessDate + "'";
                    networkAccessDate = /\d{4}-\d{1,2}-\d{1,2}/g.exec(networkAccessDate)[0];
                }
                obj.NetworkAccessDate = networkAccessDate;
                obj.CarOwner = element.carOwner;
                obj.Contacts = element.contacts;
                obj.ContactPhone = element.contactPhone;
                obj.MonitoringDeviceModel = element.monitoringDeviceModel;
                obj.Manufacturer = element.manufacturer;
                obj.AnnouncementBatch = element.announcementBatch;
                obj.InstallPosition = element.installPosition;
                obj.InstallTest = element.installTest;
                obj.CameraNum = element.cameraNum;
                obj.Remarks = element.remarks;

                intelligentVideoNetworkAccessProveData.push(obj);
            });
        },
    });
    return intelligentVideoNetworkAccessProveData;
}

//返回动态生成的表单
function GetStr(intelligentVideoNetworkAccessProveData) {
    //动态生成表单
    let str = ""
    let sum = 1;
    intelligentVideoNetworkAccessProveData.forEach(function (a) {
        str += "<tr >";
        str += " <td style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><input name='ic'  type='checkbox' style='margin-left:15px' value='" + a.Id + " '></td>";
        str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5'>" + sum + "</td>";
        str += " <td  style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><a name='btn_del' style=' width: 40px;color: #2300ff;margin-left:25px' onclick=Del('" + a.Id + "')>删除</a><a name='btn_modify' style=' width: 40px;color: #2300ff;margin-left:20px' onclick=Edit('" + a.Id + "')>修改</a></td>";
        for (let key in a) {
            //将null变成空白，不要转为" "否则在后端将json转为集合时会报错
            a[key] = (a[key] == "null" || a[key] == null) ? "" : a[key];
            if (key == "EquipmentName" || key == "NetworkAccessType" || key == "ComplyWithSuBiao" ||key == "BelongingBusiness" || key == "IsPrintedStr" || key == "CarOwner" || key == "Contacts" || key == "ContactPhone" || key == "CarNum" || key == "LicensePlateColor" || key == "TerminalID" || key == "FrameNumber" || key == "MonitoringDeviceModel" || key == "Manufacturer" || key == "AnnouncementBatch" || key == "InstallPosition" || key == "InstallTest"|| key == "NetworkAccessDate" || key == "CameraNum" || key == "Remarks") {
                str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '>" + a[key] + "</td>";
            }
        }
        str += "</tr>";
        sum += 1;
    })

    return str;
}
