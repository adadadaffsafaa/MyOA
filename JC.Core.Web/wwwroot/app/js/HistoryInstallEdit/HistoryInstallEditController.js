define(["app", "js/HistoryInstallEdit/HistoryInstallEditView", "jquery"], function (app, HistoryInstallEditView, $) {

    var $$ = Dom7;

    //定义点击按钮
    var bindings = [

    ];

    //初始化
    function init(query) {
        console.log("进入历史安装详情");
        console.log("接收传值主键id:" + query.id);
        console.log("用户名id:" + app.user.id);

        var CKSIMInfo = GetID_CKSIMInfo(query.id);

        HistoryInstallEditView.render({
            model: JSON.parse(CKSIMInfo),//表单显示数据
            userId: app.user.id,
            bindings: bindings,//调用点击事件
        });


    }

    var numCGPJ = 0;
    var numSXTPJ = 0;
    var numCCPJ = 0;
    var numAZR = 0;

    var Installlevel = "";//安装等级
    var InstallTime = "";//安装时间

    //根据id查询仓库Sim卡车辆
    function GetID_CKSIMInfo(id) {
        //console.log("进入-获取单任务");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'APPInstall/GetID_CKSIMInfo?userid=' + app.user.id + "&id=" + id;
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {

                //赋值给全局变量，给保存成功后自动转跳会上一页
                Installlevel = JSON.parse(data).installLevel;
                InstallTime = JSON.parse(data).installTime;

                //定时器加载:等待页面加载完后进行加载
                setTimeout(() => {
                    console.log("————————初始化加载————————");
                    /*var id = $("#id").val();*/

                    //转换为json标准格式
                    console.log("查询的表单数据设备名称：" + JSON.parse(data).ckSimEquipment);
                    //设备加载
                    var ajaxUrl = app.postUrl + 'APPInstall/GetSBName';
                    if (JSON.parse(data).ckSimEquipment != null) {
                        console.log("设备不为空");
                        $("#CKSimEquipment").append("<option selected value='" + JSON.parse(data).ckSimEquipment + "' selected='selected'>" + JSON.parse(data).ckSimEquipment + "</option>");
                        $("#CKSimEquipmentNumber").val(JSON.parse(data).ckSimEquipmentNumber);
                        //加载字典设备名称
                        app.f7.request({
                            url: ajaxUrl,
                            method: "Post",
                            async: false,//必须要同步，而不是异步
                            success: function (data_, status, xhr) {
                                var ddr = JSON.parse(data_)
                                for (var k in ddr) {
                                    console.log("设备" + ddr[k]["typeName"]);
                                    //下拉框中不存在的就往里面加
                                    if (JSON.parse(data).ckSimEquipment != ddr[k]["typeName"]) {
                                        $("#CKSimEquipment").append("<option selected value='" + ddr[k]["typeName"] + "'>" + ddr[k]["typeName"] + "</option>");
                                    }
                                }
                            }
                        });
                    } else {
                        console.log("设备为空");
                        //加载字典设备名称
                        app.f7.request({
                            url: ajaxUrl,
                            method: "Post",
                            async: false,//必须要同步，而不是异步
                            success: function (data_, status, xhr) {
                                var ddr = JSON.parse(data_)
                                for (var k in ddr) {
                                    console.log("设备" + ddr[k]["typeName"]);
                                    //下拉框加载
                                    $("#CKSimEquipment").append("<option selected value='" + ddr[k]["typeName"] + "'>" + ddr[k]["typeName"] + "</option>");
                                }
                            }
                        });
                    }

                    //加载油针长宽高
                    if (JSON.parse(data).oilNeedle != null) {
                        var strs = new Array(); //定义一数组 
                        strs = JSON.parse(data).oilNeedle.split("|"); //字符分割 
                        for (i = 0; i < JSON.parse(data).oilNeedle.length; i++) {
                            $("#OilNeedle_C").val(strs[0]);
                            $("#OilNeedle_K").val(strs[1]);
                            $("#OilNeedle_G").val(strs[2]);
                        }
                    }

                    //常规配件加载 
                    $.ajax({
                        url: app.postUrl + "APPInstall/GetParts_CGPJ?id=" + id,    //请求的url地址
                        dataType: "json",   //返回格式为json
                        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
                        //data: { "id": "value" },    //参数值
                        type: "Post",   //请求方式
                        success: function (req) {
                            //请求成功时处理
                            console.log(req);
                            numCGPJ = req.length;//计算后面添加设备起始的位置

                            //第一次加载，配件有几个就加载几个下拉框
                            for (var i = 0; i < req.length; i++) {
                                var tables = $('#CGPJ_DIV');
                                var addtr = $("<li class='item-content item-input rep' id='LI'" + i + ">" +
                                    "<div class= 'item-inner'>" +
                                    "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>常规配件</div>" +
                                    "<div class='item-input-wrap input-dropdown-wrap'>" +
                                    "<input id='CGPJID" + i + "' name='CGPJID_' style='display:none'/>" +
                                    "<select id= 'RegularAccessories" + i + "' name = 'RegularAccessories_' placeholder = 'Please choose...'>" +

                                    "</select>" +
                                    "</div>" +
                                    "<input style='text-align:center' id = 'RegularAccessoriesNumber" + i + "' name = 'RegularAccessoriesNumber_' type = 'number' placeholder ='数量' value=''>" +
                                    "<input type='button' id='RmoverCGPJ" + i + "' name='rmlink_CGPJ' value='删除' />" +
                                    "</div>" +
                                    "</li >");
                                addtr.appendTo(tables);
                                $("#CGPJID" + i).val(req[i]["id"]);
                                $("#RegularAccessories" + i).append("<option selected value='" + req[i]["partsName"] + "' selected='selected'>" + req[i]["partsName"] + "</option>");
                                $("#RegularAccessoriesNumber" + i).val(req[i]["partsNum"]);
                            }

                            //拼接加载下拉框字典
                            var ajaxUrl = app.postUrl + 'APPInstall/GetPartsName_Regular';
                            $.ajax({
                                url: ajaxUrl,//请求的url地址
                                dataType: "json",   //返回格式为json
                                async: true,//请求是否异步，默认为异步，这也是ajax重要特性
                                type: "Post",   //请求方式
                                success: function (data, status, xhr) {
                                    //请求成功时处理
                                    console.log("初始化加载:" + data);
                                    for (var i = 0; i < numCGPJ; i++) {
                                        for (var j = 0; j < data.length; j++) {
                                            console.log("字典常规配件" + i + data[j]["typeName"]);
                                            //判断是否相同，不相同的往里面追加
                                            if (req[i]["partsName"] != data[j]["typeName"]) {
                                                $("#RegularAccessories" + i).append("<option value='" + data[j]["typeName"] + "'>" + data[j]["typeName"] + "</option>");
                                            }
                                        }
                                    }
                                },

                            });

                            //删除行
                            //用来绑定事件(使用unbind避免重复绑定)
                            $("[name=rmlink_CGPJ]").unbind().click(function () {
                                //将LI移除
                                $(this).parent().parent().remove();
                            })

                        },
                    });

                    //摄像头配件
                    $.ajax({
                        url: app.postUrl + "APPInstall/GetParts_SXTPJ?id=" + id,    //请求的url地址
                        dataType: "json",   //返回格式为json
                        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
                        //data: { "id": "value" },    //参数值
                        type: "Post",   //请求方式
                        success: function (req) {
                            //请求成功时处理
                            console.log(req);
                            numSXTPJ = req.length;//计算后面添加设备起始的位置

                            //第一次加载，配件有几个就加载几个下拉框
                            for (var i = 0; i < req.length; i++) {
                                var tables = $('#SXTPJ_DIV');
                                var addtr = $("<li class='item-content item-input rep_SXT' id='LI" + i + "'>" +
                                    "<div class= 'item-inner'>" +
                                    "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>摄像头配件</div>" +
                                    "<div class='item-input-wrap input-dropdown-wrap'>" +
                                    "<input id='SXTPJID" + i + "' name='SXTPJID_' style='display:none'/>" +
                                    "<select id= 'CameraAccessories" + i + "' name = 'CameraAccessories_' placeholder = 'Please choose...' >" +

                                    "</select>" +
                                    "</div>" +
                                    "<input style='text-align:center' id = 'CameraAccessoriesNumber" + i + "' name = 'CameraAccessoriesNumber_' type = 'number' placeholder ='数量' value=''>" +
                                    "<input type='button' name='rmlink_SXTPJ' value='删除' />" +
                                    "</div>" +
                                    "</li >");
                                addtr.appendTo(tables);
                                $("#SXTPJID" + i).val(req[i]["id"]);
                                $("#CameraAccessories" + i).append("<option selected value='" + req[i]["partsName"] + "' selected='selected'>" + req[i]["partsName"] + "</option>");
                                $("#CameraAccessoriesNumber" + i).val(req[i]["partsNum"]);
                            }

                            //拼接加载下拉框字典
                            var ajaxUrl = app.postUrl + 'APPInstall/GetPartsName_SXT';
                            $.ajax({
                                url: ajaxUrl,//请求的url地址
                                dataType: "json",   //返回格式为json
                                async: true,//请求是否异步，默认为异步，这也是ajax重要特性
                                type: "Post",   //请求方式
                                success: function (data, status, xhr) {
                                    //请求成功时处理
                                    console.log("初始化加载:" + data);
                                    for (var i = 0; i < numSXTPJ; i++) {
                                        for (var j = 0; j < data.length; j++) {
                                            console.log("字典摄像配件" + i + data[j]["typeName"]);
                                            //判断是否相同，不相同的往里面追加
                                            if (req[i]["partsName"] != data[j]["typeName"]) {
                                                $("#CameraAccessories" + i).append("<option value='" + data[j]["typeName"] + "'>" + data[j]["typeName"] + "</option>");
                                            }
                                        }
                                    }
                                },

                            });

                            //删除行
                            //用来绑定事件(使用unbind避免重复绑定)
                            $("[name=rmlink_SXTPJ]").unbind().click(function () {
                                //将LI移除
                                $(this).parent().parent().remove();
                            })

                        },
                    });

                    //存储配件
                    $.ajax({
                        url: app.postUrl + "APPInstall/GetParts_CCPJ?id=" + id,    //请求的url地址
                        dataType: "json",   //返回格式为json
                        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
                        //data: { "id": "value" },    //参数值
                        type: "Post",   //请求方式
                        success: function (req) {
                            //请求成功时处理
                            console.log(req);
                            numCCPJ = req.length;//计算后面添加设备起始的位置

                            //第一次加载，配件有几个就加载几个下拉框
                            for (var i = 0; i < req.length; i++) {
                                var tables = $('#CCPJ_DIV');
                                var addtr = $("<li class='item-content item-input rep_CC' id='LI" + i + "'>" +
                                    "<div class= 'item-inner'>" +
                                    "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>存储配件</div>" +
                                    "<div class='item-input-wrap input-dropdown-wrap'>" +
                                    "<input id='CCPJID" + i + "' name='CCPJID_' style='display:none'/>" +
                                    "<select id= 'StorageAccessories" + i + "' name = 'StorageAccessories_' placeholder = 'Please choose...' >" +

                                    "</select>" +
                                    "</div>" +
                                    "<input style='text-align:center' id = 'StorageAccessoriesNumber" + i + "' name = 'StorageAccessoriesNumber_' type = 'number' placeholder ='数量' value=''>" +
                                    "<input type='button' name='rmlink_CCPJ' value='删除' />" +
                                    "</div>" +
                                    "</li >");
                                addtr.appendTo(tables);
                                $("#CCPJID" + i).val(req[i]["id"]);
                                //给文本框赋值
                                $("#StorageAccessories" + i).append("<option selected value='" + req[i]["partsName"] + "' selected='selected'>" + req[i]["partsName"] + "</option>");
                                $("#StorageAccessoriesNumber" + i).val(req[i]["partsNum"]);
                            }

                            //拼接加载下拉框字典
                            var ajaxUrl = app.postUrl + 'APPInstall/GetPartsName_CC';
                            $.ajax({
                                url: ajaxUrl,//请求的url地址
                                dataType: "json",   //返回格式为json
                                async: true,//请求是否异步，默认为异步，这也是ajax重要特性
                                type: "Post",   //请求方式
                                success: function (data, status, xhr) {
                                    //请求成功时处理
                                    console.log("初始化加载:" + data);
                                    for (var i = 0; i < numCCPJ; i++) {
                                        for (var j = 0; j < data.length; j++) {
                                            console.log("字典存储配件" + i + data[j]["typeName"]);
                                            //判断是否相同，不相同的往里面追加
                                            if (req[i]["partsName"] != data[j]["typeName"]) {
                                                $("#StorageAccessories" + i).append("<option value='" + data[j]["typeName"] + "'>" + data[j]["typeName"] + "</option>");
                                            }
                                        }
                                    }
                                },
                            });

                            //删除行
                            //用来绑定事件(使用unbind避免重复绑定)
                            $("[name=rmlink_CCPJ]").unbind().click(function () {
                                //将LI移除
                                $(this).parent().parent().remove();
                            })

                        },
                    });

                    //技服是否完成安装(安装单是否完成)
                    //alert(JSON.parse(data).jfsfwcaz);
                    if (JSON.parse(data).jfsfwcaz == "已完成") {
                        $("#JFSFWCAZ").append("<option selected='selected' value='已完成'>已完成</option>");
                        $("#JFSFWCAZ").append("<option value='未完成'>未完成</option>");
                    } else if (JSON.parse(data).jfsfwcaz == "未完成") {
                        $("#JFSFWCAZ").append("<option value='已完成'>已完成</option>");
                        $("#JFSFWCAZ").append("<option selected='selected' value='未完成'>未完成</option>");
                    }

                    //安装人加载...
                    $.ajax({
                        url: app.postUrl + "APPInstall/GetParts_AZR?id=" + id,    //请求的url地址
                        dataType: "json",   //返回格式为json
                        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
                        //data: { "id": "value" },    //参数值
                        type: "Post",   //请求方式
                        success: function (req) {
                            //请求成功时处理
                            numAZR = req.length;//计算后面添加设备起始的位置

                            //第一次加载，配件有几个就加载几个下拉框
                            for (var i = 0; i < req.length; i++) {
                                //alert("安装人：" + req[i]["value"]);
                                var tables = $('#AZR_DIV');
                                var addtr = $("<li class='item-content item-input rep_AZR' id='LI" + i + "'>" +
                                    "<div class= 'item-inner'>" +
                                    "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>安装人</div>" +
                                    "<div class='item-input-wrap input-dropdown-wrap'>" +
                                    "<select id= 'InstallersPeople" + i + "' name = 'InstallersPeople_' placeholder = 'Please choose...' >" +

                                    "</select>" +
                                    "</div>" +
                                    "<input type='button' name='rmlink_AZR' value='删除' />" +
                                    "</div>" +
                                    "</li >");
                                addtr.appendTo(tables);
                                //给文本框赋值
                                $("#InstallersPeople" + i).append("<option selected value='" + req[i]["value"] + "' selected='selected'>" + req[i]["value"] + "</option>");
                            }

                            //拼接加载下拉框数据
                            var ajaxUrl = app.postUrl + 'APPInstall/GetAZRName_AZR?id=' + id;
                            $.ajax({
                                url: ajaxUrl,//请求的url地址
                                dataType: "json",   //返回格式为json
                                async: true,//请求是否异步，默认为异步，这也是ajax重要特性
                                type: "Post",   //请求方式
                                success: function (data, status, xhr) {
                                    //请求成功时处理
                                    console.log("初始化加载:" + data);
                                    for (var i = 0; i < numAZR; i++) {
                                        for (var j = 0; j < data.length; j++) {
                                            console.log("安装人：" + i + data[j]["value"]);
                                            //判断是否相同，不相同的往里面追加
                                            if (req[i]["value"] != data[j]["value"]) {
                                                $("#InstallersPeople" + i).append("<option value='" + data[j]["value"] + "'>" + data[j]["value"] + "</option>");
                                            }
                                        }
                                    }
                                },
                            });

                            //删除行
                            //用来绑定事件(使用unbind避免重复绑定)
                            $("[name=rmlink_AZR]").unbind().click(function () {
                                //将LI移除
                                $(this).parent().parent().remove();
                            })

                        },
                    });



                    console.log("项目负责人：" + JSON.parse(data).xmPerson)
                    console.log("安装人：" + JSON.parse(data).technicalService)


                }, 100)

                GetValue = data;
            }
        });

        return GetValue;
    }

    //将数据返回
    return {
        init: init
    };
});