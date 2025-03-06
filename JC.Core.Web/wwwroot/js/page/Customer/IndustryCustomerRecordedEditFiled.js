$("#Select").click(function (e) {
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

//点击编辑具体车辆付款申请信息
function edit() {
    var money = $("#Money").val();

    //用于判断输入的是否是数字
    var re = /^[0-9]+.?[0-9]*$/;

    if (!re.test(money)) {
        layer.msg("请输入数子");
        return false;
    } else if (money == 0) {
        layer.msg("应收金额不能为0");
        return false;
    } else if (money < 0) {
        layer.msg("应收金额不能小于0");
        return false;
    } else if ((money.toString()).indexOf(".") != -1 && money.toString().split('.')[1].length > 2) { //判断金额里是否有小数部分，如果有就判断小数部门是否超过三位
        layer.msg("应收金额不能为三位小数");
        return false;
    }

    var BusinessContacts = $("#BusinessContacts").val();
    if (common.isEmpty(BusinessContacts)) {
        layer.msg("业务联系人不能为空");
        return false;
    }
    var feeType = $("#FeeType").val();
    if (common.isEmpty(feeType)) {
        layer.msg("不能为空");
        return false;
    }
    
    var costomerUnit = $("#CostomerUnit").val();
    var carCount = $("#CarCount").val();
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();

    parent.layer.open({
        title: "编辑具体车辆付款申请信息",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomerRecorded/Edit?CostomerUnit=' + costomerUnit + "&CarCount=" + carCount + "&FeeType=" + feeType + "&Money=" + money + "&IndustryCustomerAccountId=" + industryCustomerAccountId],
        closeBtn: 1,
        area: ['90%', '95%'],
        success: function (dom) {
            
        },
        end: function () {
            //获取最新的本地数组（经过修改以及删除后的）
            arrayIndustryCarRecorded = JSON.parse(localStorage.getItem("arrayIndustryCarRecorded"));

            //这是用于在编辑生成付款车辆信息页面里客户对车辆信息进行的删改操作完关闭页面后将保存的数组传入后端对数据库的数据进行更改
            $.ajax({
                type: 'POST',
                url: '/IndustryCustomerRecorded/Array',	//这是后端接口的url
                data: { allArray: JSON.stringify(arrayIndustryCarRecorded), industryCustomerAccountId: industryCustomerAccountId },
                dataType: 'json',
                success: function (dom) {
                    //刷新页面
                    window.location.reload();
                },
            });
        },
    });
}

//关闭当前页面
function btnBack() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};

//车辆信息数据数组
let arrayIndustryCarRecorded = [];

$(document).ready(function () {
    var costomerUnit = $("#CostomerUnit").val();
    var money = $("#Money").val();
    var carCount = $("#CarCount").val();
    var feeType = $("#FeeType").val();
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    //获取本地的数组
    arrayIndustryCarRecorded = JSON.parse(localStorage.getItem("arrayIndustryCarRecorded"));

    //但数组不为空时统计出数组里的金额总数
    if (arrayIndustryCarRecorded !== null) {
        var Money = 0.0;
        arrayIndustryCarRecorded.forEach(function (a) {
            Money = Money + parseFloat(a.Money);
        });
    }
    //调用查询车辆信息数组的方法，并将返回的数组赋值给arrayIndustryCarRecorded全局变量数组
    if ((arrayIndustryCarRecorded == null || Money != money) && money != 0) {
        arrayIndustryCarRecorded = GetCarArray(costomerUnit, feeType, money, carCount, industryCustomerAccountId);
        //将数组存储在本地
        localStorage.setItem("arrayIndustryCarRecorded", JSON.stringify(arrayIndustryCarRecorded));
    }

    //调用生成表单的方法，参数为车辆信息数组
    var str = GetStr(arrayIndustryCarRecorded);

    //将创建好的内容放入tbody标签内
    $("#J_TbData").html(str);

    //获取复选框
    var all = $("#all");
    var single = document.getElementsByName("ic");

    /***************复选框功能,实现全选或者全不选****************/
    all.click(function (e) {
        for (var i = 0; i < single.length; i++) {
            single[i].checked = this.checked;
        }
    })

    //查询过滤
    $("#btnSearch").click(function (e) {
        //过滤掉查询条件后的车辆信息数组
        let selectArray = [];

        selectArray = arrayIndustryCarRecorded;
        //清除表格数据
        $("#J_TbData").remove();
        $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

        var CarNum = $("#CarNum").val();
        var TerminalID = $("#TerminalID").val();
        var StartNextTimePayDate = $("#StartNextTimePayDate").val();
        var EndNextTimePayDate = $("#EndNextTimePayDate").val();
        if (CarNum == "" && TerminalID == "" && StartNextTimePayDate == "" && EndNextTimePayDate == "") {
            selectArray = arrayIndustryCarRecorded;
        }

        //对车牌号码进行过滤
        selectArray = selectArray.filter(function (item) {
            //有查询车牌号码时，返回模糊等于车牌号码的对象
            if (CarNum != "") {
                //判断车牌是否为空，车牌为空的话会导致match报错
                if (item.CarNum != null) {
                    return item.CarNum.match(CarNum) != null
                }
            } else {
                return selectArray
            }
        });

        //对车载号进行过滤
        selectArray = selectArray.filter(function (item) {
            //有查询车载号码时，返回模糊等于车载号码的对象
            if (TerminalID != "") {
                if (item.TerminalID != null) {
                    return item.TerminalID.match(TerminalID) != null
                }
            } else {
                return selectArray
            }
        });

        //对下次缴费开始时间进行过滤
        selectArray = selectArray.filter(function (item) {
            //有下次缴费开始时间时，返回服务开始时间大于下次缴费开始时间的对象
            if (StartNextTimePayDate != "") {
                if (item.ServiceBeginTime != null) {
                    return item.ServiceBeginTime > StartNextTimePayDate
                }
            } else {
                return selectArray
            }
        });

        //对下次缴费结束时间进行过滤
        selectArray = selectArray.filter(function (item) {
            //有下次缴费结束时间时，返回服务开始时间小于下次缴费结束时间的对象
            if (EndNextTimePayDate != "") {
                if (item.ServiceBeginTime != null) {
                    return item.ServiceBeginTime < EndNextTimePayDate
                }
            } else {
                return selectArray
            }
        });

        //调用生成表单的方法，参数为车辆信息数组
        var str = GetStr(selectArray);

        //将创建好的内容放入tbody标签内
        $("#J_TbData").html(str);
    });

});

var com = {
    //批量查询，获取批量查询条件以及动态生成查询后的数据表格
    batchIndustryCustomerMessageQuery: function () {
        //获取本地的数组
        arrayIndustryCarRecorded = JSON.parse(localStorage.getItem("arrayIndustryCarRecorded"));
        layer.open({
            title: "批量查询",
            type: 2,
            area: ['40%', '85%'],
            content: ['/IndustryCustomerRecorded/BatchQuery'],
            btn: ['查询', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                var res = window["layui-layer-iframe" + index].callbackdata();
                var field = res["Field"];
                var separator = res["Separator"];
                var content = res["Content"];
                content = content.replace(/\ +/g, "");
                //去掉回车换行        
                content = content.replace(/[\r\n]/g, "");

                //最后关闭弹出层
                layer.close(index);

                //清除表格数据
                $("#J_TbData").remove();
                $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

                //过滤掉批量查询条件后的车辆信息数组
                var allSelectArray = [];

                if (field == "车牌") {

                    //将车牌号按分隔符分割出车牌数组
                    content = content.substring(1, content.length);
                    var sArray = content.split(separator);
                    var contentArray = new Array(sArray.length);
                    for (var i = 0; i < sArray.length; i++) {
                        contentArray[i] = separator + sArray[i];
                    }

                    //对车牌号码进行过滤
                    for (var i = 0; i < contentArray.length; i++) {
                        arrayIndustryCarRecorded.forEach(function (a) {
                            if (contentArray.length > 0) {
                                if (a.CarNum != null && a.CarNum == contentArray[i]) {
                                    allSelectArray.push(a);
                                }
                            }
                        })
                    }
                } else if (field == "车载") {

                    //将车载字符串按照指定长度分割
                    if (separator > 0) {
                        var contentArray = new Array();
                    }
                    for (var i = 0; i < content.length; i += parseInt(separator)) {
                        if ((content.length - i) > separator)//如果是，就截取
                        {
                            contentArray.push(content.substr(i, separator));
                        }
                        else {
                            contentArray.push(content.substring(i));//如果不是，就截取最后剩下的那部分
                        }
                    }

                    //对车载号进行过滤
                    for (var i = 0; i < contentArray.length; i++) {
                        arrayIndustryCarRecorded.forEach(function (a) {
                            if (contentArray.length > 0) {
                                if (a.TerminalID != null && a.TerminalID == contentArray[i]) {
                                    allSelectArray.push(a);
                                }
                            }
                        })
                    }
                }
                    //调用生成表单的方法，参数为车辆信息数组
                    var str = GetStr(allSelectArray);
                    //将创建好的内容放入tbody标签内
                    $("#J_TbData").html(str);
                }
        });
    },
    //批量编辑操作，获取批量编辑后的数据以及动态生成查询后的数据表格,将可以编辑的字段数据传入页面展示
    AllEditIndustryCustomerMessageQuery: function () {
        //获取到复选框
        var single = document.getElementsByName("ic");
        var idArray = [];

        for (var i = 0; i < single.length; i++) {
            //判断该复选框是否被选中
            if (single[i].checked == true) {
                //将复选框的value存到数组里
                idArray.push(single[i].value);
            }
        }
        //有复选框被选中时才会进入
        if (idArray.length > 0) {
            //去掉字符串后面的空格
            for (var k = 0; k < idArray.length; k++) {
                idArray[k] = idArray[k].replace(/(\s*$)/g, "");
            }
            //批量编辑的备注
            var  batchRemarks = "";
            //批量编辑的车辆数
            var sum = 0;
            //批量编辑选择车辆的车牌号字符串
            var carNum = "";
            arrayIndustryCarRecorded.forEach(function (item) {
                for (var j = 0; j < idArray.length; j++) {
                    if (idArray[j] == item.Id) {
                        carNum = item.CarNum +","+ carNum;
                        sum += 1;
                    }
                }
            })
            carNum = carNum.substring(0, carNum.lastIndexOf(','));
            batchRemarks = "此次批量操作了" + sum + "辆车：【" + carNum + "】";
            layer.open({
                title: "批量编辑",
                type: 2,
                area: ['70%', '90%'],
                content: ['/IndustryCustomerRecorded/AllEditPage'],
                success: function (dom) {
                    var a = $(dom[0]).find("iframe").eq(0).contents();
                    a.find("#BatchRemarks").val(batchRemarks);
                },
                btn: ['保存', '返回'],
                yes: function (index) {
                    //当点击‘确定’按钮的时候，获取弹出层返回的值
                    var res = window["layui-layer-iframe" + index].callbackdata();
                    let obj = Object.create(null);
                    obj.MotorCade = res["MotorCade"];
                    obj.ServiceBeginTime = res["ServiceBeginTime"];
                    obj.ServiceEndTime = res["ServiceEndTime"];
                    obj.Month = res["Month"];
                    obj.ServiceFee = res["ServiceFee"];
                    obj.InstallFee = res["InstallFee"];
                    obj.Money = res["Money"];
                    obj.PreferentialAmount = res["PreferentialAmount"];
                    obj.PreferentialMonths = res["PreferentialMonths"];
                    obj.Remarks = res["Remarks"];

                    //最后关闭弹出层
                    layer.close(index);

                    //清除表格数据
                    $("#J_TbData").remove();
                    $("#J_Table").append('<tbody  id="J_TbData"></tbody >');
                    for (var i = 0; i < idArray.length; i++) {
                        arrayIndustryCarRecorded.forEach(function (item) {
                            if (idArray.length > 0) {
                                //去掉字符串后面的空格
                                var id = idArray[i].replace(/(\s*$)/g, "");
                                if (item.Id != null && id == item.Id) {
                                    if (obj.MotorCade != "") {
                                        item.MotorCade = obj.MotorCade;
                                    }
                                    if (obj.ServiceBeginTime != "") {
                                        item.ServiceBeginTime = obj.ServiceBeginTime;
                                    }
                                    if (obj.ServiceEndTime != "") {
                                        item.ServiceEndTime = obj.ServiceEndTime;
                                    }
                                    if (obj.Month != "" && obj.Month != 0) {
                                        item.Month = obj.Month;
                                    }
                                    if (obj.ServiceFee != 0 && obj.ServiceFee != "") {
                                        item.ServiceFee = obj.ServiceFee;
                                    }
                                    if (obj.InstallFee != 0 && obj.InstallFee != "") {
                                        item.InstallFee = obj.InstallFee;
                                    }
                                    if (obj.Money != 0 && obj.Money != "") {
                                        item.Money = obj.Money;
                                    }
                                    if (obj.PreferentialAmount != 0 && obj.PreferentialAmount != "") {
                                        item.PreferentialAmount = obj.PreferentialAmount;
                                    }
                                    if (obj.PreferentialMonths != 0 && obj.PreferentialMonths != "") {
                                        item.PreferentialMonths = obj.PreferentialMonths;
                                    }
                                    if (obj.Remarks != "") {
                                        item.Remarks = obj.Remarks;
                                    }
                                }
                            }
                        })
                    }
                    //将数组存储在本地
                    localStorage.setItem("arrayIndustryCarRecorded", JSON.stringify(arrayIndustryCarRecorded));
                    //调用生成表单的方法，参数为车辆信息数组
                    var str = GetStr(arrayIndustryCarRecorded);
                    //将创建好的内容放入tbody标签内
                    $("#J_TbData").html(str);
                }
            });
        } else {
            layer.msg("请选择你要编辑的数据");
        }
    },
    //添加车辆操作
    AddIndustryCustomerMessage: function () {
        arrayIndustryCarRecorded = JSON.parse(localStorage.getItem("arrayIndustryCarRecorded"));
        if (arrayIndustryCarRecorded !== null && arrayIndustryCarRecorded.length > 0) {
            let costomerUnit = $("#CostomerUnit").val();
            let feeType = $("#FeeType").val();
            let money = $("#Money").val();
            let industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
            $.ajax({
                type: 'POST',
                url: "/IndustryCustomerMessage/GetCustomerVehicles",
                dataType: 'json',
                traditional: true,
                data: { CostomerUnit: costomerUnit, FeeType: feeType, IndustryCustomerAccountId: industryCustomerAccountId },
                async: false,
                success: function (res) {
                    parent.layer.open({
                        title: "添加付款车辆",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/IndustryCustomerRecorded/Add?CostomerUnit=' + costomerUnit + '&FeeType=' + feeType + '&Money=' + money + '&IndustryCustomerAccountId=' + industryCustomerAccountId + '&CarCount=' + res],
                        area: ['90%', '95%'],
                        closeBtn: 1,
                        end: function () {
                            arrayIndustryCarRecorded = JSON.parse(localStorage.getItem("arrayIndustryCarRecorded"));
                            $("#J_TbData").remove();
                            $("#J_Table").append('<tbody  id="J_TbData"></tbody >');
                            //调用生成表单的方法，参数为车辆信息数组
                            var str = GetStr(arrayIndustryCarRecorded);
                            //将创建好的内容放入tbody标签内
                            $("#J_TbData").html(str);
                        }
                    });
                }
            });
        }
    }
};
//编辑操作，获取编辑后的数据以及动态生成查询后的数据表格,将可以编辑的字段数据传入页面展示
function EditIndustryCustomerMessageQuery(id, MotorCade, Month, ServiceBeginTime, ServiceEndTime, ServiceFee, InstallFee, Money, PreferentialAmount, PreferentialMonths, Remarks) {
    //将null转化为空白
    MotorCade = (MotorCade == null || MotorCade == "null") ? " " : MotorCade;
    Remarks = (Remarks == null || Remarks == "null") ? " " : Remarks;
    layer.open({
        title: "修改",
        type: 2,
        area: ['70%', '80%'],
        content: ['/IndustryCustomerRecorded/EditPage?Id=' + id + '&MotorCade=' + MotorCade + '&Month=' + Month + '&ServiceBeginTime=' + ServiceBeginTime + '&ServiceEndTime=' + ServiceEndTime + '&ServiceFee=' + ServiceFee + '&InstallFee=' + InstallFee + '&Money=' + Money + '&PreferentialAmount=' + PreferentialAmount + '&PreferentialMonths=' + PreferentialMonths + '&Remarks=' + Remarks],
        btn: ['保存', '返回'],
        yes: function (index) {
            //当点击‘确定’按钮的时候，获取弹出层返回的值
            var res = window["layui-layer-iframe" + index].callbackdata();
            let obj = Object.create(null);
            obj.Id = id;
            obj.MotorCade = res["MotorCade"];
            obj.ServiceBeginTime = res["ServiceBeginTime"];
            obj.ServiceEndTime = res["ServiceEndTime"];
            obj.Month = res["Month"];
            obj.ServiceFee = res["ServiceFee"];
            obj.InstallFee = res["InstallFee"];
            obj.Money = res["Money"];
            obj.PreferentialAmount = res["PreferentialAmount"];
            obj.PreferentialMonths = res["PreferentialMonths"];
            obj.Remarks = res["Remarks"];


            const serviceFee = Number.parseFloat(obj.ServiceFee);
            const installFee = Number.parseFloat(obj.InstallFee);
            const money = Number.parseFloat(obj.Money);

            if (Number.isNaN(serviceFee) || Number.isNaN(installFee) || Number.isNaN(money)) {
                layer.msg("费用请输入有效的数字");
                return false;
            }

            if (serviceFee <= 0 && installFee <= 0) {
                layer.msg("安装费跟服务费不能都小于等于0");
                return false;
            }

            if (money <= 0) {
                layer.msg("金额不能小于等于0");
                return false;
            }

            const fee = +(serviceFee + installFee).toFixed(2);
            const checkedMoney = +money.toFixed(2);

            if (fee !== checkedMoney) {
                layer.msg("安装费+服务费 要等于金额");
                return false;
            }

            //最后关闭弹出层
            layer.close(index);

            //清除表格数据
            $("#J_TbData").remove();
            $("#J_Table").append('<tbody  id="J_TbData"></tbody >');

            arrayIndustryCarRecorded.forEach(function (item) {
                if (obj.Id != "") {
                    if (item.Id != null && item.Id == obj.Id) {
                        item.Id = obj.Id;
                        item.MotorCade = obj.MotorCade;
                        item.ServiceBeginTime = obj.ServiceBeginTime;
                        item.ServiceEndTime = obj.ServiceEndTime;
                        item.Month = obj.Month;
                        item.ServiceFee = obj.ServiceFee;
                        item.InstallFee = obj.InstallFee;
                        item.Money = obj.Money;
                        item.PreferentialAmount = obj.PreferentialAmount;
                        item.PreferentialMonths = obj.PreferentialMonths;
                        item.Remarks = obj.Remarks;
                    }
                }
            })
            //将数组存储在本地
            localStorage.setItem("arrayIndustryCarRecorded", JSON.stringify(arrayIndustryCarRecorded));
            //调用生成表单的方法，参数为车辆信息数组
            var str = GetStr(arrayIndustryCarRecorded);
            //将创建好的内容放入tbody标签内
            $("#J_TbData").html(str);
        }
    });
}
//删除操作方法
function del(Id) {

    //点击删除的车辆id
    var deleteId = Id;

    //查询出数组里的车辆id与点击删除的车辆id相同的数组坐标
    for (var i = 0; i < arrayIndustryCarRecorded.length; i++) {
        if (arrayIndustryCarRecorded[i].Id == deleteId) {
            //弹窗提示信息框
            parent.layer.confirm("是否删除车牌号为" + arrayIndustryCarRecorded[i].CarNum + "的数据", {
                title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                area: ['400px', '200px'],
                btn: ['确认', '取消']
            }, function (index) {
                parent.layer.close(index);
                //将数组上该坐标的数据删除，1为删除的数量
                arrayIndustryCarRecorded.splice(i, 1)
                //将旧的本地数组清除
                localStorage.removeItem("arrayIndustryCarRecorded");
                //重新将数组存储到本地
                localStorage.setItem("arrayIndustryCarRecorded", JSON.stringify(arrayIndustryCarRecorded));
                //调用生成表单的方法，参数为车辆信息数组
                var str = GetStr(arrayIndustryCarRecorded);
                //将创建好的内容放入tbody标签内
                $("#J_TbData").html(str);
            });
            break;
        }
    }
}

//预览
function previews() {
    //获取本地的数组
    arrayIndustryCarRecorded = JSON.parse(localStorage.getItem("arrayIndustryCarRecorded"));
    //动态生成表单
    var str = ""
    var sum = 1;
    //用于统计车辆信息数组里的金额总数
    var Money = 0.0;
    var costomerUnit = $("#CostomerUnit").val();
    var feeType = $("#FeeType").val();
    var businessContacts = $("#BusinessContacts").val();
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    //应收金额
    var allMoney = $("#Money").val();
    //将金额转化为大写
    var allMoneyChinese = changeNumMoneyToChinese(allMoney);
    var date = new Date()
    //将时间转化为带有中文年月日的格式
    var nowTime = CNDateString(date.toLocaleDateString());
    //将时间只保留年月日
    var nowTimeYear = date.getFullYear();

    var carCount = $("#CarCount").val();

    //用于判断输入的是否是数字
    var re = /^[0-9]+.?[0-9]*$/;

    if (!re.test(allMoney)) {
        layer.msg("请输入数子");
        return false;
    } else if (allMoney == 0) {
        layer.msg("应收金额不能为0");
        return false;
    } else if (allMoney < 0) {
        layer.msg("应收金额不能小于0");
        return false;
    } else if ((allMoney.toString()).indexOf(".") != -1 && allMoney.toString().split('.')[1].length > 2) { //判断金额里是否有小数部分，如果有就判断小数部门是否超过三位
        layer.msg("应收金额不能为三位小数");
        return false;
    } else {
        //当数组为空时,调用后端接口将所选车辆的信息查出
        if (arrayIndustryCarRecorded==null) {
            arrayIndustryCarRecorded = GetCarArray(costomerUnit, feeType, allMoney, carCount,industryCustomerAccountId);
        }
        arrayIndustryCarRecorded.forEach(function (a) {
            str += "<tr >";
            str += "<td style='height: 35px;text-align: center; border:1px solid #dedede; '>" + sum + "</td>";
            for (var key in a) {
                //将null变成空白，不要转为" "否则在后端将json转为集合时会报错
                a[key] = (a[key] == "null" || a[key] == null) ? "" : a[key];
                if (key == "MotorCade" || key == "CarNum" || key == "TerminalID" || key == "ServiceBeginTime" || key == "ServiceEndTime" || key == "Month" || key == "InstallFee" || key == "ServiceFee" || key == "Money" || key == "PreferentialAmount" || key == "PreferentialMonths" || key == "Remarks") {
                    str += "<td style='height: 35px;text-align: center; border:1px solid #dedede; '>" + a[key] + "</td>";
                }
            }
            str += "</tr>";
            sum += 1;
        });
        if (arrayIndustryCarRecorded.length > 0) {
            //拿到数组的金额总和
            arrayIndustryCarRecorded.forEach(function (a) {
                Money = Money + parseFloat(a.Money);
            });
            //将输入的金额与数组金额总和比较
            if (Money.toFixed(2) != parseFloat(allMoney).toFixed(2)) {
                layer.msg("应收金额不对，应收金额为：" + Money.toFixed(2));
            } else {
                layer.open({
                    title: "查看付款申请",
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: ['/IndustryCustomerRecorded/Preview?CostomerUnit=' + costomerUnit + '&FeeType=' + feeType + '&NowTime=' + nowTime + '&BusinessContacts=' + businessContacts + '&NowTimeYear=' + nowTimeYear + '&AllMoney=' + allMoney + '&allMoneyChinese=' + allMoneyChinese],
                    area: ['90%', '95%'],
                    closeBtn: 1,
                    shadeClose: true,
                    success: function (dom) {
                        var a = $(dom[0]).find("iframe").eq(0).contents();
                        //清除表格数据
                        a.find("#J_TbData").remove();
                        //重新创建标签
                        a.find("#J_Table").append('<tbody  id="J_TbData"></tbody >');
                        //将自定义的标签插入到J_TbData里面
                        a.find("#J_TbData").html(str);
                    },
                    end: function () {
                        $("#table_list").trigger("reloadGrid");
                    },
                });
            }
        }
    }
}

//生成付款申请
function payFiled() {
    //获取本地的数组
    arrayIndustryCarRecorded = JSON.parse(localStorage.getItem("arrayIndustryCarRecorded"));

    //用于统计车辆信息数组里的金额总数
    var Money = 0.0;
    var costomerUnit = $("#CostomerUnit").val();
    var feeType = $("#FeeType").val();
    //应收金额
    var allMoney = $("#Money").val();
    var carCount = $("#CarCount").val();
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();

    //用于判断输入的是否是数字
    var re = /^[0-9]+.?[0-9]*$/;

    if (!re.test(allMoney)) {
        layer.msg("请输入数子");
        return false;
    } else if (allMoney == 0) {
        layer.msg("应收金额不能为0");
        return false;
    } else if (allMoney < 0) {
        layer.msg("应收金额不能小于0");
        return false;
    } else if ((allMoney.toString()).indexOf(".") != -1 && allMoney.toString().split('.')[1].length > 2) { //判断金额里是否有小数部分，如果有就判断小数部门是否超过三位
        layer.msg("应收金额不能为三位小数");
        return false;
    } else {
        //当数组为空时,调用后端接口将所选车辆的信息查出
        if (arrayIndustryCarRecorded == null) {
            arrayIndustryCarRecorded = GetCarArray(costomerUnit, feeType, allMoney, carCount, industryCustomerAccountId);
        }
        if (arrayIndustryCarRecorded.length > 0) {
             //拿到数组的金额总和
            arrayIndustryCarRecorded.forEach(function (a) {
                Money = Money + parseFloat(a.Money);
            });
            //将输入的金额与数组金额总和比较
            if (Money.toFixed(2) != parseFloat(allMoney).toFixed(2)) {
                layer.msg("应收金额不对，应收金额为：" + Money.toFixed(2));
            } else {
                arrayIndustryCarRecorded.forEach(function (a) {
                    a.receivablesMoney = allMoney;
                });
                layer.open({
                    title: "生成付款申请",
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: ['/IndustryCustomerRecorded/PayFiled'],
                    area: ['60%', '60%'],
                    closeBtn: 1,
                    shadeClose: true,
                    success: function (dom) {
                        var a = $(dom[0]).find("iframe").eq(0).contents();
                        a.find("#Download").click(function (e) {
                            layer.msg("正在导出...")
                            $.ajax({
                                type: 'POST',
                                traditional: true,
                                url: '/IndustryCustomerRecorded/Download',	//这是后端接口的url
                                data: { allArray: JSON.stringify(arrayIndustryCarRecorded), industryCustomerAccountId: industryCustomerAccountId, isDownloadSelfMadeNumber: false  },
                                success: function (data) {
                                    if (data) {
                                        window.location.href = "/UploadFile/" + data;//数据的文件路径
                                        layer.msg("导出完毕")
                                    }
                                }
                            });
                        });
                        a.find("#DownloadSelfMadeNumber").click(function (e) {
                            layer.msg("正在导出...")
                            $.ajax({
                                type: 'POST',
                                traditional: true,
                                url: '/IndustryCustomerRecorded/Download',	//这是后端接口的url
                                data: { allArray: JSON.stringify(arrayIndustryCarRecorded), industryCustomerAccountId: industryCustomerAccountId, isDownloadSelfMadeNumber: true },
                                success: function (data) {
                                    if (data) {
                                        window.location.href = "/UploadFile/" + data;//数据的文件路径
                                        layer.msg("导出完毕")
                                    }
                                }
                            });
                        });
                    },
                    end: function () {
                        $("#table_list").trigger("reloadGrid");
                    },
                });
            }
        }
    }
}

//返回查询的车辆信息数组
function GetCarArray(costomerUnit, feeType, allMoney, carCount,industryCustomerAccountId) {
    var arrayIndustryCarRecorded = [];
    $.ajax({
        type: 'POST',
        url: "/IndustryCustomerRecorded/GetCarFiled",	//这是后端接口的url
        dataType: 'json',
        traditional: true,
        data: { CostomerUnit: costomerUnit, FeeType: feeType, Money: allMoney, CarCount: carCount, IndustryCustomerAccountId: industryCustomerAccountId },
        async: false,
        success: function (res) {
            //将后端查出的数据依次给前端数组赋值
            res.forEach(element => {
                let obj = Object.create(null);
                obj.MotorCade = element.motorCade;
                obj.CarNum = element.carNum;
                obj.TerminalID = element.terminalID;
                //对服务初始时间跟截至时间进行格式化只保留年月日
                let ServiceBeginTime = '';
                let ServiceEndTime = '';
                if (element.serviceEndTime != null && element.serviceBeginTime != null) {
                    ServiceBeginTime = "'" + element.serviceBeginTime + "'";
                    ServiceEndTime = "'" + element.serviceEndTime + "'";
                    ServiceBeginTime = /\d{4}-\d{1,2}-\d{1,2}/g.exec(ServiceBeginTime)[0];
                    ServiceEndTime = /\d{4}-\d{1,2}-\d{1,2}/g.exec(ServiceEndTime)[0];
                }
                obj.ServiceBeginTime = ServiceBeginTime;
                obj.ServiceEndTime = ServiceEndTime;
                obj.Month = element.month;
                obj.ServiceFee = element.serviceFee;
                obj.InstallFee = element.installFee;
                obj.Money = element.money;
                obj.PreferentialAmount = element.preferentialAmount;
                obj.PreferentialMonths = element.preferentialMonths;
                obj.Remarks = element.remarks;
                obj.Id = element.id;
                obj.CostomerUnit = element.costomerUnit;
                obj.State = element.state;
                obj.MemberShipGroup = element.memberShipGroup;
                obj.CostomerType = element.costomerType;
                obj.FirstSigner = element.firstSigner;
                obj.FirstSigningTime = element.firstSigningTime;
                obj.BelongingBusiness = element.belongingBusiness;
                obj.SelfMadeNumber = element.selfMadeNumber;
                obj.UseState = element.useState;
                obj.FeeType = feeType;
                obj.BusinessContacts = element.businessContacts;
                obj.ReceivablesMoney = allMoney;
                obj.BelongingBusinessId = element.belongingBusinessId;
                obj.UpdateTime = element.updateTime;
                obj.Updater = element.updater;
                obj.CreateDateTime = element.createDateTime;
                obj.Creator = element.creator;
                obj.BasicinformationId = element.basicinformationId;
                obj.EntryBusiness = element.entryBusiness;
                obj.EntryMoney = element.entryMoney;
                obj.EntryTime = element.entryTime;
                obj.EntryType = element.entryType;
                obj.AuditState = element.auditState;
                obj.AuditStateRemarks = element.auditStateRemarks;
                obj.IndustryCustomerAccountId = element.industryCustomerAccountId;
                obj.InstallAccountId = element.installAccountId;
                obj.FirstSignerId = element.FirstSignerId;
                obj.EntryBusinessId = element.EntryBusinessId;
                arrayIndustryCarRecorded.push(obj);
            });
        },
    });
    return arrayIndustryCarRecorded;
}


//返回动态生成的表单 arrayIndustryCarRecorded:车辆信息数组
function GetStr(arrayIndustryCarRecorded) {
    //动态生成表单
    var str = ""
    var sum = 1;
    if (arrayIndustryCarRecorded != null || arrayIndustryCarRecorded.length) {
        arrayIndustryCarRecorded.forEach(function (a) {
            str += "<tr >";
            str += " <td style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><input name='ic'  type='checkbox' style='margin-left:14px' value='" + a.Id + " '></td>";
            str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5'>" + sum + "</td>";
            str += " <td  style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><a name='btn_del' style=' width: 40px;color: #2300ff;margin-left:20px' onclick=del('" + a.Id + "')>删除</a><a name='btn_modify' style=' width: 40px;color: #2300ff;margin-left:10px' onclick=EditIndustryCustomerMessageQuery('" + a.Id + "','" + a.MotorCade + "','" + a.Month + "','" + a.ServiceBeginTime + "','" + a.ServiceEndTime + "','" + a.ServiceFee + "','" + a.InstallFee + "','" + a.Money + "','" + a.PreferentialAmount + "','" + a.PreferentialMonths + "','" + a.Remarks + "')>修改</a></td>";
            for (var key in a) {
                //将null变成空白，不要转为" "否则在后端将json转为集合时会报错
                a[key] = (a[key] == "null" || a[key] == null) ? "" : a[key];
                if (key == "MotorCade" || key == "CarNum" || key == "TerminalID" || key == "ServiceBeginTime" || key == "ServiceEndTime" || key == "Month" || key == "InstallFee" || key == "ServiceFee" || key == "Money" || key == "PreferentialAmount" || key == "PreferentialMonths" || key == "Remarks") {
                    str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '>" + a[key] + "</td>";
                }
            }
            str += "</tr>";
            sum += 1;
            })
    }    

    return str;
}

//将阿拉伯数字转化为大写
function changeNumMoneyToChinese(money) {
    var cnNums = new Array("零", "壹", "贰", "叁", "肆", "伍", "陆", "柒", "捌", "玖"); //汉字的数字
    var cnIntRadice = new Array("", "拾", "佰", "仟"); //基本单位
    var cnIntUnits = new Array("", "万", "亿", "兆"); //对应整数部分扩展单位
    var cnDecUnits = new Array("角", "分", "毫", "厘"); //对应小数部分单位
    var cnInteger = "整"; //整数金额时后面跟的字符
    var cnIntLast = "元"; //整型完以后的单位
    var maxNum = 999999999999999.9999; //最大处理的数字
    var IntegerNum; //金额整数部分
    var DecimalNum; //金额小数部分
    var ChineseStr = ""; //输出的中文金额字符串
    var parts; //分离金额后用的数组，预定义
    var Symbol = ""; //正负值标记
    if (money == "") {
        return "";
    }

    money = parseFloat(money);
    if (money >= maxNum) {
        alert('超出最大处理数字');
        return "";
    }
    if (money == 0) {
        ChineseStr = cnNums[0] + cnIntLast + cnInteger;
        return ChineseStr;
    }
    if (money < 0) {
        money = -money;
        Symbol = "负 ";
    }
    money = money.toString(); //转换为字符串
    if (money.indexOf(".") == -1) {
        IntegerNum = money;
        DecimalNum = '';
    } else {
        parts = money.split(".");
        IntegerNum = parts[0];
        DecimalNum = parts[1].substr(0, 4);
    }
    if (parseInt(IntegerNum, 10) > 0) { //获取整型部分转换
        var zeroCount = 0;
        var IntLen = IntegerNum.length;
        for (var i = 0; i < IntLen; i++) {
            var n = IntegerNum.substr(i, 1);
            var p = IntLen - i - 1;
            var q = p / 4;
            var m = p % 4;
            if (n == "0") {
                zeroCount++;
            } else {
                if (zeroCount > 0) {
                    ChineseStr += cnNums[0];
                }
                zeroCount = 0; //归零
                ChineseStr += cnNums[parseInt(n)] + cnIntRadice[m];
            }
            if (m == 0 && zeroCount < 4) {
                ChineseStr += cnIntUnits[q];
            }
        }
        ChineseStr += cnIntLast;
        //整型部分处理完毕
    }
    if (DecimalNum != '') { //小数部分
        var decLen = DecimalNum.length;
        for (var i = 0; i < decLen; i++) {
            var n = DecimalNum.substr(i, 1);
            if (n != '0') {
                ChineseStr += cnNums[Number(n)] + cnDecUnits[i];
            }
        }
    }
    if (ChineseStr == '') {
        ChineseStr += cnNums[0] + cnIntLast + cnInteger;
    } else if (DecimalNum == '') {
        ChineseStr += cnInteger;
    }
    ChineseStr = Symbol + ChineseStr;

    return ChineseStr;
}

//将时间由xxxx/xx/xx变成xxxx年xx月xx日
function CNDateString(date) {
    var dateString = date.toString()
    var dateArray = dateString.split("/");
    var nowTime = dateArray[0] + "年";
    if (dateArray[1].length < 2) {
        dateArray[1] = "0" + dateArray[1];
    }
    if (dateArray[2].length < 2) {
        dateArray[2] = "0" + dateArray[2];
    }
    nowTime = nowTime + dateArray[1] + "月" + dateArray[2] + "日";
    return nowTime;
}