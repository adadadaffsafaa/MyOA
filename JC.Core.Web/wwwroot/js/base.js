var arrayEntityField;
(function () {
    //基础扩展Start
    //日期扩展
    Date.prototype.format = function (fmt) {
        var o = {
            "M+": this.getMonth() + 1, //月份   
            "d+": this.getDate(), //日   
            "H+": this.getHours(), //小时   
            "m+": this.getMinutes(), //分   
            "s+": this.getSeconds(), //秒   
            "q+": Math.floor((this.getMonth() + 3) / 3), //季度   
            "S": this.getMilliseconds() //毫秒   
        };
        if (/(y+)/.test(fmt))
            fmt = fmt.replace(RegExp.$1, (this.getFullYear() + "").substr(4 - RegExp.$1.length));
        for (var k in o) {
            if (o.hasOwnProperty(k)) {
                if (new RegExp("(" + k + ")").test(fmt))
                    fmt = fmt.replace(RegExp.$1, (RegExp.$1.length === 1) ? (o[k]) : (("00" + o[k]).substr(("" + o[k]).length)));
            }
        }
        return fmt;
    };
    //字符串扩展
    String.prototype.getDate = function () {
        var res = /\d{13}/.exec(this);
        var date = new Date(parseInt(res));
        return date.format("yyyy-MM-dd HH:mm:ss");
    };
})();
var XPage = {
    DelData: function (url) {
        var delDatas = JucheapGrid.GetDataTableDeleteData();
        if (delDatas.Len > 0 && delDatas.Data.length > 0) {
            parent.layer.confirm("确认要操作这" + delDatas.Len + "条数据？", function () {
                var btn = $("#btnDel");
                btn.button('loading');
                $.ajax({
                    url: url,
                    type: "POST",
                    dataType: "json",
                    data: JSON.stringify(delDatas.Data),
                    contentType: "application/json, charset=utf-8",
                    success: function (res) {
                        btn.button('reset');
                        if (res.flag) {
                            parent.layer.msg("操作成功", { icon: 1 });
                            $("#table_list").trigger("reloadGrid");
                        } else {
                            parent.layer.msg("操作失败：" + res.msg, { icon: 2 });
                        }
                    }
                });
            });
        } else {
            parent.layer.alert("请选择要操作的数据！");
        }
    },



    GoTo: function (btn, url) {
        $(btn).button("loading");
        window.location.href = url;
    },

    //搜索jqGrid
    Search: function (json) {
        var postData = $("#table_list").jqGrid("getGridParam", "postData");
        $.extend(postData, json);
        $("#table_list").setGridParam({ search: true }).trigger("reloadGrid", [{ page: 1 }]);
    },

    DoPost: function (btn, url, data, suc_callback, fail_callback) {
        var hasBtn = btn != null;
        if (hasBtn) {
            $(btn).button("loading");
        }
        var myRequestAjax = $.ajax({
            url: url,
            type: "POST",
            data: data,
            dataType: "JSON",
            success: function (res) {
                if (hasBtn) {
                    $(btn).button("reset");
                }
                if (res.flag) {
                    if (suc_callback == null || typeof (suc_callback) == 'undefined')
                        parent.layer.alert("操作成功");
                    else
                        suc_callback.call(this, res);
                } else {
                    if (fail_callback == null || typeof (fail_callback) == 'undefined')
                        parent.layer.alert("操作失败：" + res.msg);
                    else
                        fail_callback.call(this, res);
                }
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (hasBtn) {
                    $(btn).button("reset");
                }
                if (status === "timeout") {//超时,status还有success,error等值的情况
                    myRequestAjax.abort();
                    parent.layer.alert("请求超时，请刷新页面重试");
                }
                if (status === "error") {
                    myRequestAjax.abort();
                    parent.layer.alert("请求失败，请刷新页面重试");
                }
            }
        });
    }
};


var XPagesOne = {
    //根据id删除具体某一条数据时
    Del: function (url) {
        if (parent.layer.confirm("确认要操作这条数据？")) {
            var btn = $("#btnDel");
            btn.button('loading');
            $.ajax({
                url: url,
                type: "POST",
                dataType: "json",
                data: JSON.stringify(),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    btn.button('reset');
                    if (res.flag) {
                        parent.layer.alert("操作成功");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        parent.layer.alert("操作失败：" + res.msg);
                    }
                }
            });
        }
    },
    //搜索jqGrid
    Search_one: function (json) {
        var postData = $("#table_list_one").jqGrid("getGridParam", "postData");
        $.extend(postData, json);
        $("#table_list_one").setGridParam({ search: true }).trigger("reloadGrid", [{ page: 1 }]);
    },

    //不是Grid列表形式刪除时用
    DelData: function (url) {
        console.log(delDatas);
        var delDatas = JucheapGrid.GetDataTableDeleteData();
        if (parent.layer.confirm("确认要操作这条数据？")) {
            var btn = $("#btnDel");
            btn.button('loading');
            $.ajax({
                url: url,
                type: "POST",
                dataType: "json",
                data: JSON.stringify(delDatas.Data),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    btn.button('reset');
                    if (res.flag) {
                        parent.layer.alert("操作成功");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        parent.layer.alert("操作失败：" + res.msg);
                    }
                }
            });
        }
    },

    //第二个Grid列表的删除时用
    DelData_one: function (url) {
        var delDatas = JucheapGrid.GetDataTableDeleteData_one();
        if (delDatas.Len > 0 && delDatas.Data.length > 0) {
            if (parent.layer.confirm("确认要操作这" + delDatas.Len + "条数据？")) {
                var btn = $("#btnDel");
                btn.button('loading');
                $.ajax({
                    url: url,
                    type: "POST",
                    dataType: "json",
                    data: JSON.stringify(delDatas.Data),
                    contentType: "application/json, charset=utf-8",
                    success: function (res) {
                        btn.button('reset');
                        if (res.flag) {
                            parent.layer.alert("操作成功");
                            $("#table_list_one").trigger("reloadGrid");
                        } else {
                            parent.layer.alert("操作失败：" + res.msg);
                        }
                    }
                });
            }
        } else {
            parent.layer.alert("请选择要操作的数据！");
        }
    },
    //第三个Grid列表的删除时用
    DelData_tow: function (url) {
        var delDatas = JucheapGrid.GetDataTableDeleteData_one();
        if (delDatas.Len > 0 && delDatas.Data.length > 0) {
            if (parent.layer.confirm("确认要操作这" + delDatas.Len + "条数据？")) {
                var btn = $("#btnDel");
                btn.button('loading');
                $.ajax({
                    url: url,
                    type: "POST",
                    dataType: "json",
                    data: JSON.stringify(delDatas.Data),
                    contentType: "application/json, charset=utf-8",
                    success: function (res) {
                        btn.button('reset');
                        if (res.flag) {
                            parent.layer.alert("操作成功");
                            $("#table_list_tow").trigger("reloadGrid");
                        } else {
                            parent.layer.alert("操作失败：" + res.msg);
                        }
                    }
                });
            }
        } else {
            parent.layer.alert("请选择要操作的数据！");
        }
    },





    GoTo: function (btn, url) {
        $(btn).button("loading");
        window.location.href = url;
    },

    //搜索jqGrid
    Search: function (json) {
        var postData = $("#table_list").jqGrid("getGridParam", "postData");
        $.extend(postData, json);
        $("#table_list").setGridParam({ search: true }).trigger("reloadGrid", [{ page: 1 }]);
    },

    DoPost: function (btn, url, data, suc_callback, fail_callback) {
        var hasBtn = btn != null;
        if (hasBtn) {
            $(btn).button("loading");
        }
        var myRequestAjax = $.ajax({
            url: url,
            type: "POST",
            data: data,
            dataType: "JSON",
            success: function (res) {
                if (hasBtn) {
                    $(btn).button("reset");
                }
                if (res.flag) {
                    if (suc_callback == null || typeof (suc_callback) == 'undefined')
                        parent.layer.alert("操作成功");
                    else
                        suc_callback.call(this, res);
                } else {
                    if (fail_callback == null || typeof (fail_callback) == 'undefined')
                        parent.layer.alert("操作失败：" + res.msg);
                    else
                        fail_callback.call(this, res);
                }
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (hasBtn) {
                    $(btn).button("reset");
                }
                if (status === "timeout") {//超时,status还有success,error等值的情况
                    myRequestAjax.abort();
                    parent.layer.alert("请求超时，请刷新页面重试");
                }
                if (status === "error") {
                    myRequestAjax.abort();
                    parent.layer.alert("请求失败，请刷新页面重试");
                }
            }
        });
    }
};

var common = {
    //判断字符是否为空的方法
    isEmpty: function (obj) {
        if (typeof obj == "undefined" || obj == null || obj == "") {
            return true;
        } else {
            return false;
        }
    },
    //日期月份/天的显示，如果是1位数，则在前面加上'0'
    getFormatDate: function (arg) {
        if (arg == undefined || arg == '') {
            return '';
        }

        var re = arg + '';
        if (re.length < 2) {
            re = '0' + re;
        }
        return re;
    },
    fieldSet: function (tableName) {
        parent.layer.open({
            title: "设置列表字段",
            skin: 'demo-class',
            type: 2,
            content: ['/UserClassField/Add?className=' + tableName],
            area: ['65%', '50%'],
            maxmin: true
        });
    },
    getField: function (tableName) {
        $.ajax({
            url: "/UserClassField/GetListWithPager?ClassName=" + tableName + "&page=1&rows=100",
            dataType: "json",
            async: false,
            type: "get",
            success: function (res) {
                if (res.rows.length > 0) {
                    arrayEntityField = new Array(res.rows.length);
                    for (var i = 0; i <= res.rows.length - 1; i++) {
                        arrayEntityField.push(res.rows[i].entityField);
                    }
                }
            },
        });
    },
    fieldVisible: function (field) {
        if (arrayEntityField == undefined)
            return false;

        let index = arrayEntityField.indexOf(field);
        if (index == -1)
            return true;

        return false;
    },
    calculateSum: function (controllerName, json) {
        $.ajax({
            url: "/" + controllerName + "/CalculateSumByFilters",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(json),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                document.getElementById('calculateSum').innerHTML = res;
            }
        });
    },
    isRealNum: function (val) {
        // isNaN()函数 把空串 空格 以及NUll 按照0来处理 所以先去除
        if (val === "" || val == null) {
            return false;
        }
        if (!isNaN(val)) {
            //对于空数组和只有一个数值成员的数组或全是数字组成的字符串，isNaN返回false，例如：'123'、[]、[2]、['123'],isNaN返回false,
            //所以如果不需要val包含这些特殊情况，则这个判断改写为if(!isNaN(val) && typeof val === 'number' )
            return true;
        }
        else {
            return false;
        }
    },
    isString: function (str) {
        if (typeof str == 'string') {
            return true;
        }

        return false;
    },
    GetSelected: function (id) {
        var res = {
            Len: 0,
            Data: []
        };
        res.Data.push(id);
        res.Len = res.Data.length;
        return res;
    },
    FormDisable: function (isDisable) {
        $("input[type=text]").each(function () {
            if (isDisable) {
                $(this).prop('disabled', 'disabled');
                this.style.backgroundColor = "#e5e6e7";
            }
            else {
                $(this).prop('disabled', '');
                this.style.backgroundColor = "#FFFFFF";
            }
        });
        $("input[type=number]").each(function () {
            if (isDisable) {
                $(this).prop('disabled', 'disabled');
                this.style.backgroundColor = "#e5e6e7";
            }
            else {
                $(this).prop('disabled', '');
                this.style.backgroundColor = "#FFFFFF";
            }
        });
        $("select").each(function () {
            if (isDisable) {
                $(this).prop('disabled', 'disabled');
                this.style.backgroundColor = "#e5e6e7";
            }
            else {
                $(this).prop('disabled', '');
                this.style.backgroundColor = "#FFFFFF";
            }
        });
        $("textarea").each(function () {
            if (isDisable) {
                $(this).prop('disabled', 'disabled');
                this.style.backgroundColor = "#e5e6e7";
            }
            else {
                $(this).prop('disabled', '');
                this.style.backgroundColor = "#FFFFFF";
            }
        });
    },
    SetBackGroundColor: function (id, color) {
        var obj = document.getElementById(id);
        obj.style.backgroundColor = color;
    },
    Chunk: function (str, n) { // [str是字符串，n制定长度] JS 将一个数组按指定长度分割，组成一个新的数组集合
        var arr = [];
        var len = Math.ceil(str.length / n);
        for (var i = 0; i < len; i++) {
            if (str.length >= n) {
                var strCut = str.substring(0, n);
                arr.push(strCut);
                str = str.substring(n);
            } else {
                str = str;
                arr.push(str);
            }
        }
        return arr;
    },
    GuidValue: function () {
        var s = [];
        var hexDigits = "0123456789abcdef";
        for (var i = 0; i < 36; i++) {
            s[i] = hexDigits.substr(Math.floor(Math.random() * 0x10),1);
        }
        s[14] = "4";  // bits 12-15 of the time_hi_and_version field to 0010
        s[19] = hexDigits.substr((s[19] & 0x3) | 0x8, 1);  // bits 6-7 of the clock_seq_hi_and_reserved to 01
        s[8] = s[13] = s[18] = s[23] = "-";
        return s.join("");
    },
    batchQuery: function () {
        layer.open({
            title: "批量查询",
            type: 2,
            area: ['30%', '65%'],
            content: ['/BasicInformation/BatchQuery'],
            btn: ['查询', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                var res = window["layui-layer-iframe" + index].callbackdata();
                var field = res["Field"];
                var separator = res["Separator"];
                var checkstatus = res["CheckStatus"];
                var content = res["Content"];
                //去掉空格,换行，tab键，标点符号
                content = content.replace(/[\s\.,\/#!$%\^&\*;:{}=\-_`~\[\]\\\|！@￥+?><"'|【】；’、。，《》？——！@=·~``……：”‘]/g, '');
                var batchQueryId = common.GuidValue();
                var json = {
                    BatchQueryId: batchQueryId,
                    Field: field,
                    Separator: separator,
                    CheckStatus: checkstatus,
                    Content: content
                };

                XPage.Search(json);

                //最后关闭弹出层
                layer.close(index);

                if (field == "车牌")
                    common.CallbackFunction("SetBatchQueryData", json);

                common.CallbackFunction("BatchQueryCalculateSum", json);
            },
            cancel: function () {
                //右上角关闭回调
            }
        });
    },
    batchBasicInformationQuery: function () {
        layer.open({
            title: "批量查询",
            type: 2,
            area: ['30%', '65%'],
            content: ['/BasicInformation/BatchQuery'],
            btn: ['查询', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                var res = window["layui-layer-iframe" + index].callbackdata();
                var field = res["Field"];
                var separator = res["Separator"];
                var checkstatus = res["CheckStatus"];
                var content = res["Content"];
                //去掉空格,换行，tab键，标点符号
                content = content.replace(/[\s\.,\/#!$%\^&\*;:{}=\-_`~\[\]\\\|！@￥+?><"'|【】；’、。，《》？——！@=·~``……：”‘]/g, '');
                var batchQueryId = common.GuidValue();
                var json = {
                    BatchQueryId: batchQueryId,
                    Field: field,
                    Separator: separator,
                    CheckStatus: checkstatus,
                    Content: content
                };

                XPage.Search(json);

                //最后关闭弹出层
                layer.close(index);

                common.CallbackFunction("SetBatchQueryData", json);

                common.CallbackFunction("BatchQueryCalculateSum", json);
            },
            cancel: function () {
                //右上角关闭回调
            }
        });
    },
    batchIndustryCustomerQuery: function () {
        layer.open({
            title: "批量查询",
            type: 2,
            area: ['40%', '85%'],
            content: ['/IndustryCustomer/BatchQuery'],
            btn: ['查询', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                var res = window["layui-layer-iframe" + index].callbackdata();
                var field = res["Field"];
                var separator = res["Separator"];
                var content = res["Content"];
                //去掉空格,换行，tab键，标点符号
                content = content.replace(/[\s\.,\/#!$%\^&\*;:{}=\-_`~\[\]\\\|！@￥+?><"'|【】；’、。，《》？——！@=·~``……：”‘]/g, '');
                var batchQueryId = common.GuidValue();
                var json = {
                    BatchQueryId: batchQueryId,
                    Field: field,
                    Separator: separator,
                    Content: content
                };

                XPage.Search(json);

                //最后关闭弹出层
                layer.close(index);

                if (field == "车牌号")
                    common.CallbackFunction("SetBatchQueryData", json);

                common.CallbackFunction("BatchQueryCalculateSum", json);
            },
            cancel: function () {
                //右上角关闭回调
            }
        });
    },
    batchIndustryCustomerMessageQuery: function () {
        layer.open({
            title: "批量查询",
            type: 2,
            area: ['40%', '85%'],
            content: ['/IndustryCustomerMessage/BatchQuery'],
            btn: ['查询', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                var res = window["layui-layer-iframe" + index].callbackdata();
                var field = res["Field"];
                var separator = res["Separator"];
                var content = res["Content"];
                //去掉空格,换行，tab键，标点符号
                content = content.replace(/[\s\.,\/#!$%\^&\*;:{}=\-_`~\[\]\\\|！@￥+?><"'|【】；’、。，《》？——！@=·~``……：”‘]/g, '');
                var batchQueryId = common.GuidValue();
                var json = {
                    BatchQueryId: batchQueryId,
                    Field: field,
                    Separator: separator,
                    Content: content
                };

                XPage.Search(json);

                //最后关闭弹出层
                layer.close(index);

                if (field == "车牌")
                    common.CallbackFunction("SetBatchQueryData", json);

                common.CallbackFunction("BatchQueryCalculateSum", json);
            },
            cancel: function () {
                //右上角关闭回调
            }
        });
    },
    //回调函数（用于判断当前页是否存在该函数，存在则执行该函数）
    //functionName：函数名称
    //parameter：参数
    CallbackFunction: function (functionName, parameter) {
        if (functionName in window) {
            if (typeof (eval(functionName)) == "function") {
                eval(functionName).call(document, parameter);
            }
        }
    },
    //按车牌号批量查询时，未找到的车牌号 
    //batchQueryId：批量查询Id
    NotFoundCarNums: function (batchQueryId) {
        $.ajax({
            type: "POST",
            url: '/Home/GetCacheData',
            async: true, 
            dataType: "json", //后台处理后返回的数据格式
            data: {
                key: batchQueryId
            },
            success: function (data) {//ajax请求成功后触发的方法
                var dataresponse = JSON.stringify(data);
                var obj = JSON.parse(dataresponse);
                if (!common.isEmpty(obj.data) && obj.data !== "空值")
                    parent.layer.alert(
                        "<div style='max-height:300px;overflow:auto;word-break:break-all;'>" +
                        "<span style='font-size:15px;font-weight:bold;'>未查询到的车牌号为：</span><br>" +
                        "<pre style='white-space:pre-wrap;font-size:14px;'>" + obj.data + "</pre></div>",
                        { area: ['800px', '400px'], title: "提示", shadeClose: true }
                    );
            },
            error: function (msg) {//ajax请求失败后触发的方法
                alert(JSON.stringify(msg));
            }
        });
    },
    NotFoundTerminalId: function (batchQueryId) {
        $.ajax({
            type: "POST",
            url: '/Home/GetCacheData',
            async: true,
            dataType: "json", //后台处理后返回的数据格式
            data: {
                key: batchQueryId
            },
            success: function (data) {//ajax请求成功后触发的方法
                var dataresponse = JSON.stringify(data);
                var obj = JSON.parse(dataresponse);
                if (!common.isEmpty(obj.data) && obj.data !== "空值")
                    parent.layer.alert(
                        "<div style='max-height:300px;overflow:auto;word-break:break-all;'>" +
                        "<span style='font-size:15px;font-weight:bold;'>未查询到的车载号为：</span><br>" +
                        "<pre style='white-space:pre-wrap;font-size:14px;'>" + obj.data + "</pre></div>",
                        { area: ['800px', '400px'], title: "提示", shadeClose: true }
                    );
            },
            error: function (msg) {//ajax请求失败后触发的方法
                parent.layer.alert(JSON.stringify(msg));

            }
        });
    },
    //如果一个数是负数，则返回0，否则返回原数
    IFNegativeNumReturnZero: function (num) {
        return (num < 0) ? 0 : num;
    }
};