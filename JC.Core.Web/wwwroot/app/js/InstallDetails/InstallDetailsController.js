define(["app", "js/InstallDetails/InstallDetailsView", "jquery"], function (app, InstallDetailsView, $) {

    var $$ = Dom7;

    //定义点击按钮
    var bindings = [
        //左上角返回安装列表按钮
        {
            element: '.back_List',
            event: 'click',
            handler: BackToList
        },
        //项目负责人结单按钮
        {
            element: '.Install-over-link',
            event: 'click',
            handler: saveOverInstall
        },
        {
            //（项目负责人）更新Update按钮
            element: '.Install-save-link',
            event: 'click',
            handler: saveInstall
        },
        {
            //（技服）更新Update按钮
            element: '.Install-save-JFlink',
            event: 'click',
            handler: JFsaveInstall
        },
        //常规配件
        {
            element: '.Add_CGPJ',
            event: 'click',
            handler: GetCGPJ
        },
        //摄像头配件
        {
            element: '.Add_SXTPJ',
            event: 'click',
            handler: GetSXTPJ
        },
        //存储配件
        {
            element: '.Add_CCPJ',
            event: 'click',
            handler: GetCCPJ
        },
        //技服人员加载按钮
        {
            element: '.Add_AZRY',
            event: 'click',
            handler: GetAZR
        },
    ];

    //初始化
    function init(query) {
        console.log("进入安装详情");
        console.log("接收传值主键id:" + query.id);
        console.log("用户名id:" + app.user.id);

        var CKSIMInfo = GetID_CKSIMInfo(query.id);

        InstallDetailsView.render({
            model: JSON.parse(CKSIMInfo),//表单显示数据
            userId: app.user.id,
            bindings: bindings,//调用点击事件
        });

        //页面加载完后对标签进行操作
        var jf = JFSFWC();

        //“是否收款”下拉框的触发事件
        $(".smart-select-init").on('smartselect:close', function () {
            var smartSelect = app.f7.smartSelect.get('.smart-select-init');
            console.log("触发是否收款：" + smartSelect.getValue());
            //判断联动显示
            if (smartSelect.getValue() == "是") {

                $("#Money").css('display', '');
                $("#UncollectedYY").css('display', 'none');

            } else if (smartSelect.getValue() == "否") {
                $("#Money").css('display', 'none');
                $("#UncollectedYY").css('display', '');
            }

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
                    var GetCKid = $("#id").val();
                    console.log("主键id:" + GetCKid);

                    //加载安装模式
                    if (JSON.parse(data).installationMode == "移装" && JSON.parse(data).installationMode == "") {
                        $("#Used_CarDiv").css('display', '');
                    }

                    //转换为json标准格式
                    console.log("初始化加载设备名称：" + JSON.parse(data).ckSimEquipment);
                    //设备加载
                    if (JSON.parse(data).ckSimEquipment != null && JSON.parse(data).ckSimEquipment != "") {
                        console.log("设备不为空");
                        //加载仓库Sim卡设备
                        $("#CKSimEquipment").append("<option selected value='" + JSON.parse(data).ckSimEquipment + "'>" + JSON.parse(data).ckSimEquipment + "</option>");
                        $("#CKSimEquipmentNumber").val(JSON.parse(data).ckSimEquipmentNumber);
                        //显示卫星定位装置模式下拉框 - 使用 show() 方法确保显示
                        $("#GpsDeviceModeDiv").show();
                        //加载卫星定位装置模式的值
                        if (JSON.parse(data).gpsDeviceMode != null && JSON.parse(data).gpsDeviceMode != "") {
                            $("#GpsDeviceMode").val(JSON.parse(data).gpsDeviceMode);
                        }
                        //加载字典设备名称
                        app.f7.request({
                            url: app.postUrl + 'APPInstall/GetInstallSBName?id=' + GetCKid,
                            method: "Post",
                            async: false,//必须要同步，而不是异步
                            success: function (data_, status, xhr) {
                                var ddr = JSON.parse(data_)
                                for (var k in ddr) {
                                    console.log("设备" + ddr[k]["value"]);
                                    //下拉框中不存在的就往里面加
                                    if (JSON.parse(data).ckSimEquipment != ddr[k]["value"]) {
                                        $("#CKSimEquipment").append("<option value='" + ddr[k]["value"] + "'>" + ddr[k]["value"] + "</option>");
                                    }
                                }
                            }
                        });
                    } else {
                        console.log("设备为空");
                        //隐藏卫星定位装置模式下拉框
                        $("#GpsDeviceModeDiv").hide();
                        //加载字典设备名称
                        app.f7.request({
                            url: app.postUrl + 'APPInstall/GetInstallSBName?id=' + GetCKid,
                            method: "Post",
                            async: false,//必须要同步，而不是异步
                            success: function (data_, status, xhr) {
                                var ddr = JSON.parse(data_)
                                for (var k in ddr) {
                                    console.log("设备" + ddr[k]["value"]);
                                    //下拉框加载
                                    $("#CKSimEquipment").append("<option value='" + ddr[k]["value"] + "'>" + ddr[k]["value"] + "</option>");
                                }
                            }
                        });
                    }

                    //在设备名称加载完成后，再次检查并显示/隐藏卫星定位装置模式下拉框
                    setTimeout(function () {
                        var currentEquipmentValue = $("#CKSimEquipment").val();
                        console.log("检查设备名称当前值：" + currentEquipmentValue);
                        if (currentEquipmentValue != null && currentEquipmentValue != "") {
                            $("#GpsDeviceModeDiv").show();
                        } else {
                            $("#GpsDeviceModeDiv").hide();
                        }
                    }, 200);

                    //监听设备名称变化事件
                    $("#CKSimEquipment").on('change', function () {
                        var selectedValue = $(this).val();
                        console.log("设备名称变化，当前值：" + selectedValue);
                        if (selectedValue != null && selectedValue != "") {
                            //显示卫星定位装置模式下拉框
                            $("#GpsDeviceModeDiv").show();
                        } else {
                            //隐藏卫星定位装置模式下拉框
                            $("#GpsDeviceModeDiv").hide();
                            $("#GpsDeviceMode").val("");
                        }
                    });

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
                            console.log("常规配件加载:" + req);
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

                            //拼接加载主表常规配件下拉框
                            var ajaxUrl = app.postUrl + 'APPInstall/GetInstallCGPJPartsName?id=' + GetCKid;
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
                                            console.log("主表常规配件" + i + data[j]["value"]);
                                            //判断是否相同，不相同的往里面追加
                                            if (req[i]["partsName"] != data[j]["value"]) {
                                                $("#RegularAccessories" + i).append("<option value='" + data[j]["value"] + "'>" + data[j]["value"] + "</option>");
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

                            //拼接加载主表摄像头配件下拉框
                            var ajaxUrl = app.postUrl + 'APPInstall/GetInstallSXTPJPartsName?id=' + GetCKid;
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
                                            console.log("字典摄像配件" + i + data[j]["value"]);
                                            //判断是否相同，不相同的往里面追加
                                            if (req[i]["partsName"] != data[j]["value"]) {
                                                $("#CameraAccessories" + i).append("<option value='" + data[j]["value"] + "'>" + data[j]["value"] + "</option>");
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
                            var ajaxUrl = app.postUrl + 'APPInstall/GetInstallCCPJPartsName?id=' + GetCKid;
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
                                            console.log("字典存储配件" + i + data[j]["value"]);
                                            //判断是否相同，不相同的往里面追加
                                            if (req[i]["partsName"] != data[j]["value"]) {
                                                $("#StorageAccessories" + i).append("<option value='" + data[j]["value"] + "'>" + data[j]["value"] + "</option>");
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
                        $("#JFSFWCAZ").append("<option value='异常'>异常</option>");
                    } else if (JSON.parse(data).jfsfwcaz == "未完成") {
                        $("#JFSFWCAZ").append("<option value='已完成'>已完成</option>");
                        $("#JFSFWCAZ").append("<option value='异常'>异常</option>");
                        $("#JFSFWCAZ").append("<option selected='selected' value='未完成'>未完成</option>");
                    } else if (JSON.parse(data).jfsfwcaz == "异常") {
                        $("#JFSFWCAZ").append("<option value='已完成'>已完成</option>");
                        $("#JFSFWCAZ").append("<option  value='未完成'>未完成</option>");
                        $("#JFSFWCAZ").append("<option selected='selected' value='异常'>异常</option>");
                    }


                    //客服情况为“技服代收”时，显示是否收款字段(加载)
                    if (JSON.parse(data).customerPayment == "技服代收") {
                        //为技服代收时，显示
                        $("#HiddenSFSK").css('display', '');
                        //alert("技服代收");
                        if (JSON.parse(data).collectionOrNot == null) {
                            console.log("收款值为空！");
                            $("#CollectionOrNot").append("<option selected='selected' value='是'>是</option>");
                            $("#CollectionOrNot").append("<option value='否'>否</option>");

                        } else if (JSON.parse(data).collectionOrNot != null && JSON.parse(data).collectionOrNot == "是") {
                            console.log("是收款");
                            $("#CollectionOrNot").append("<option selected='selected' value='是'>是</option>");
                            $("#CollectionOrNot").append("<option value='否'>否</option>");

                            $("#Money").css('display', '');
                            $("#UncollectedYY").css('display', 'none');

                        } else if (JSON.parse(data).collectionOrNot != null && JSON.parse(data).collectionOrNot == "否") {
                            console.log("没收款");
                            $("#CollectionOrNot").append("<option value='是'>是</option>");
                            $("#CollectionOrNot").append("<option selected='selected' value='否'>否</option>");

                            $("#Money").css('display', 'none');
                            $("#UncollectedYY").css('display', '');
                        }

                    } else {
                        //alert("隐藏");
                        //不为技服代收时，不显示
                        $("#HiddenSFSK").css('display', 'none');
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

    //判断这个单子是否是“已完成”状态，是则技服无法修改，只有项目负责人可修改
    function JFSFWC() {
        var jfsfwcaz = $("#jfsfwcaz_BS").val();//技术是否完成
        var jsynComplete = $("#jsynComplete").val();//项目负责人是否结单
        //alert("安装是否完成：" + jfsfwcaz);
        //alert("项目负责人是否结单：" + jsynComplete);
        var xmPerson = $("#xmPerson").val();//项目负责人
        if (jfsfwcaz == "已完成") {

            var ajaxUrlUserName = app.postUrl + 'APPInstall/GetUserName?id=' + app.user.id;
            app.f7.request({
                url: ajaxUrlUserName,
                method: "Post",
                async: false,//必须要同步，而不是异步
                success: function (data_, status, xhr) {
                    //alert("当前登录人名称：" + JSON.parse(data_) + "项目负责人：" + JSON.parse(data).xmPerson);
                    var UserName = JSON.parse(data_);
                    //当前登录人不为项目负责人或者超级管理员时，安装详情单只为只读
                    if (UserName == xmPerson || UserName == "超级管理员") {
                        //判断是否结单，结单的话项目负责人也无法操作
                        if (jsynComplete == "已结单") {
                            //表单设置为只读
                            $('#CarNum').attr("readOnly", "True");//设为只读
                            $('#EquipmentID').attr("readOnly", "True");//设为只读
                            $('#SimNumber').attr("readOnly", "True");//设为只读
                            $('#FrameNumber').attr("readOnly", "True");//设为只读
                            $('#CKSimEquipment').attr("readOnly", "True");//设为只读
                            $('#CKSimEquipmentNumber').attr("readOnly", "True");//设为只读
                            $('#EquipmentModel').attr("readOnly", "True");//设为只读

                            $('#OilNeedle_C').attr("readOnly", "True");//设为只读
                            $('#OilNeedle_K').attr("readOnly", "True");//设为只读
                            $('#OilNeedle_G').attr("readOnly", "True");//设为只读
                            $('#CarFleet').attr("readOnly", "True");//设为只读
                            $('#contacts').attr("readOnly", "True");//设为只读
                            $('#contactsTelephone').attr("readOnly", "True");//设为只读
                            $('#SiteRequirements').attr("readOnly", "True");//设为只读
                            $('#MattersNeedingAttention').attr("readOnly", "True");//设为只读
                            $('#MaintenanceExperience').attr("readOnly", "True");//设为只读
                            $('#CommunicationExperience').attr("readOnly", "True");//设为只读
                            $('#JFRemarks').attr("readOnly", "True");//设为只读

                            $("#GetOverBtn").attr("disabled", true);//结单按钮不可点击
                            $("#GetOverBtn").css({ 'background-color': 'gray' });
                            $("#SaveBtn").attr("disabled", true);//保存按钮不可点击
                            $("#SaveBtn").css({ 'background-color': 'gray' });
                            app.f7.dialog.alert("此安装单【已结单】，无法进行操作...");
                        } else {
                            //安装单【已完成】且当前登录人是项目负责人时
                            app.f7.dialog.alert("当前为此安装单【项目负责人】，可进行操作");
                        }
                    } else {
                        //安装单【已完成】且当前登录人不为项目负责人时
                        app.f7.dialog.alert("【已完成】的安装单技服无法操作...");
                        //表单设置为只读
                        $('#CarNum').attr("readOnly", "True");//设为只读
                        $('#EquipmentID').attr("readOnly", "True");//设为只读
                        $('#SimNumber').attr("readOnly", "True");//设为只读
                        $('#FrameNumber').attr("readOnly", "True");//设为只读
                        $('#CKSimEquipment').attr("readOnly", "True");//设为只读
                        $('#CKSimEquipmentNumber').attr("readOnly", "True");//设为只读
                        $('#EquipmentModel').attr("readOnly", "True");//设为只读

                        $('#OilNeedle_C').attr("readOnly", "True");//设为只读
                        $('#OilNeedle_K').attr("readOnly", "True");//设为只读
                        $('#OilNeedle_G').attr("readOnly", "True");//设为只读
                        $('#CarFleet').attr("readOnly", "True");//设为只读
                        $('#contacts').attr("readOnly", "True");//设为只读
                        $('#contactsTelephone').attr("readOnly", "True");//设为只读
                        $('#SiteRequirements').attr("readOnly", "True");//设为只读
                        $('#MattersNeedingAttention').attr("readOnly", "True");//设为只读
                        $('#MaintenanceExperience').attr("readOnly", "True");//设为只读
                        $('#CommunicationExperience').attr("readOnly", "True");//设为只读
                        $('#JFRemarks').attr("readOnly", "True");//设为只读

                        $("#JFSaveBtn").attr("disabled", true);//保存按钮不可点击
                        $("#JFSaveBtn").css({ 'background-color': 'gray' });
                    }
                }
            });

        }
    }

    //add常规配件------------------------------------------------------
    function GetCGPJ() {
        var GetCKid = $("#id").val();
        console.log("主键id:" + GetCKid);
        console.log("点击常规配件");
        var tables = $('#CGPJ_DIV');
        var addtr = $("<li class='item-content item-input rep' id='LI" + numCGPJ + "'>" +
            "<div class= 'item-inner'>" +
            "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>常规配件</div>" +
            "<div class='item-input-wrap input-dropdown-wrap'>" +
            "<input id='CGPJID" + numCGPJ + "' name='CGPJID_' style='display:none'/>" +
            "<select id= 'RegularAccessories" + numCGPJ + "' name = 'RegularAccessories_' placeholder = 'Please choose...' >" +

            "</select>" +
            "</div>" +
            "<input style='text-align:center' id = 'RegularAccessoriesNumber" + numCGPJ + "' name = 'RegularAccessoriesNumber_' type = 'number' value='1' placeholder ='数量' value=''>" +
            "<input type='button' id='RmoverCGPJ" + numCGPJ + "' name='rmlink_CGPJ'  value='删除' />" +
            "</div>" +
            "</li >");
        addtr.appendTo(tables);

        //拼接加载下拉框字典
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallCGPJPartsName?id=' + GetCKid;
        $.ajax({
            url: ajaxUrl,//请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "Post",   //请求方式
            success: function (data, status, xhr) {
                //请求成功时处理
                console.log("长度：" + data.length);
                for (var i = 0; i < data.length; i++) {
                    console.log("拼多多" + numCGPJ + data[i]["value"]);
                    $("#RegularAccessories" + numCGPJ).append("<option selected value='" + data[i]["value"] + "'>" + data[i]["value"] + "</option>");
                }
                numCGPJ += 1;
            },

        });

        //删除行
        //用来绑定事件(使用unbind避免重复绑定)
        $("[name=rmlink_CGPJ]").unbind().click(function () {
            //将LI移除
            $(this).parent().parent().remove();
        })
    }

    //add摄像头配件------------------------------------------------------
    function GetSXTPJ() {
        var GetCKid = $("#id").val();
        console.log("主键id:" + GetCKid);
        console.log("点击摄像头配件");
        var tables = $('#SXTPJ_DIV');
        var addtr = $("<li class='item-content item-input rep_SXT' id='LI" + numSXTPJ + "'>" +
            "<div class= 'item-inner'>" +
            "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>摄像头配件</div>" +
            "<div class='item-input-wrap input-dropdown-wrap'>" +
            "<input id='SXTPJID" + numSXTPJ + "' name='SXTPJID_' style='display:none'/>" +
            "<select id= 'CameraAccessories" + numSXTPJ + "' name = 'CameraAccessories_' placeholder = 'Please choose...' >" +

            "</select>" +
            "</div>" +
            "<input style='text-align:center' id = 'CameraAccessoriesNumber" + numSXTPJ + "' name = 'CameraAccessoriesNumber_' type = 'number' value='1' placeholder ='数量' value=''>" +
            "<input type='button' name='rmlink_SXTPJ' value='删除' />" +
            "</div>" +
            "</li >");
        addtr.appendTo(tables);

        //拼接加载下拉框字典
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallSXTPJPartsName?id=' + GetCKid;
        $.ajax({
            url: ajaxUrl,//请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "Post",   //请求方式
            success: function (data, status, xhr) {
                //请求成功时处理
                console.log("长度：" + data.length);
                for (var i = 0; i < data.length; i++) {
                    console.log("摄像头拼多多" + numSXTPJ + data[i]["value"]);
                    $("#CameraAccessories" + numSXTPJ).append("<option selected value='" + data[i]["value"] + "'>" + data[i]["value"] + "</option>");
                }
                numSXTPJ += 1;
            },
        });

        //删除行
        //用来绑定事件(使用unbind避免重复绑定)
        $("[name=rmlink_SXTPJ]").unbind().click(function () {
            //将LI移除
            $(this).parent().parent().remove();
        })
    }

    //add存储配件------------------------------------------------------
    function GetCCPJ() {
        var GetCKid = $("#id").val();
        console.log("主键id:" + GetCKid);
        console.log("点击存储配件");
        var tables = $('#CCPJ_DIV');
        var addtr = $("<li class='item-content item-input rep_CC' id='LI" + numCCPJ + "'>" +
            "<div class= 'item-inner'>" +
            "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>存储配件</div>" +
            "<div class='item-input-wrap input-dropdown-wrap'>" +
            "<input id='CCPJID" + numCCPJ + "' name='CCPJID_' style='display:none'/>" +
            "<select id= 'StorageAccessories" + numCCPJ + "' name = 'StorageAccessories_' placeholder = 'Please choose...' >" +

            "</select>" +
            "</div>" +
            "<input style='text-align:center' id = 'StorageAccessoriesNumber" + numCCPJ + "' name = 'StorageAccessoriesNumber_' type = 'number' value='1' placeholder ='数量' value=''>" +
            "<input type='button' name='rmlink_CCPJ' value='删除' />" +
            "</div>" +
            "</li >");
        addtr.appendTo(tables);

        //拼接加载下拉框字典
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallCCPJPartsName?id=' + GetCKid;
        $.ajax({
            url: ajaxUrl,//请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "Post",   //请求方式
            success: function (data, status, xhr) {
                //请求成功时处理
                console.log("长度：" + data.length);
                for (var i = 0; i < data.length; i++) {
                    console.log("存储拼多多" + numCCPJ + data[i]["value"]);
                    $("#StorageAccessories" + numCCPJ).append("<option selected value='" + data[i]["value"] + "'>" + data[i]["value"] + "</option>");
                }
                numCCPJ += 1;
            },
        });

        //删除行
        //用来绑定事件(使用unbind避免重复绑定)
        $("[name=rmlink_CCPJ]").unbind().click(function () {
            //将LI移除(parent().parent()为上一级的上一级)
            $(this).parent().parent().remove();
        })

    }

    //add安装人
    function GetAZR() {
        console.log("点击加载安装人...");
        var tables = $('#AZR_DIV');
        var addtr = $("<li class='item-content item-input rep_AZR' id='LI" + numAZR + "'>" +
            "<div class= 'item-inner'>" +
            "<div style='margin-top:2%;font-size:18px;width:30%' class='item-title item-label'>安装人</div>" +
            "<div class='item-input-wrap input-dropdown-wrap'>" +
            "<select id= 'InstallersPeople" + numAZR + "' name = 'InstallersPeople_' placeholder = 'Please choose...' >" +

            "</select>" +
            "</div>" +
            "<input type='button' name='rmlink_AZR' value='删除' />" +
            "</div>" +
            "</li >");
        addtr.appendTo(tables);

        var id = $("#id").val();
        //拼接加载下拉框数据
        var ajaxUrl = app.postUrl + 'APPInstall/GetAZRName_AZR?id=' + id;
        $.ajax({
            url: ajaxUrl,//请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "Post",   //请求方式
            success: function (data, status, xhr) {
                //请求成功时处理
                console.log("长度：" + data.length);
                for (var i = 0; i < data.length; i++) {

                    console.log("安装人拼多多" + numAZR + data[i]["value"]);
                    $("#InstallersPeople" + numAZR).append("<option value='" + data[i]["value"] + "'>" + data[i]["value"] + "</option>");
                }
                numAZR += 1;
            },
        });

        //删除行
        //用来绑定事件(使用unbind避免重复绑定)
        $("[name=rmlink_AZR]").unbind().click(function () {
            //将LI移除
            $(this).parent().parent().remove();
        })

    }

    //---------------------------------------------------------------------
    //结单
    function saveOverInstall() {
        var jfsfwcaz = $("#JFSFWCAZ").val();//技术是否完成
        var ddr = $("#xmPerson").val();
        //alert(jfsfwcaz);
        if (jfsfwcaz == "未完成") {
            app.f7.dialog.alert("当前技术未完成，无法结单...");
        } else {

            app.f7.dialog.confirm('您确定结单吗?', '系统提示',
                function () {
                    //点击确定执行的代码

                    //【常规配件拼接】
                    var CGPJ_ID = [];
                    var state = [];
                    var stateNum = [];
                    $("input[name='CGPJID_']").each(function () {
                        CGPJ_ID.push($(this).val());
                    })
                    $("select[name='RegularAccessories_']").each(function () {
                        state.push($(this).val());
                    })
                    $("input[name='RegularAccessoriesNumber_']").each(function () {
                        stateNum.push($(this).val());
                    })
                    //数组转字符串
                    var Stringarr_ID = CGPJ_ID.toString();
                    var Stringarr_box = state.toString();
                    var StringarrNum_box = stateNum.toString();
                    $("#RegularAccessoriesID").val(Stringarr_ID);
                    $("#RegularAccessories").val(Stringarr_box);
                    $("#RegularAccessoriesNumber").val(StringarrNum_box);
                    console.log("常规配件：ID" + Stringarr_ID + "名称：" + Stringarr_box + "数量：" + StringarrNum_box);

                    //【摄像头配件】
                    var SXTPJ_ID = [];
                    var state_SXTPJ = [];
                    var stateNum_SXTPJ = [];
                    $("input[name='SXTPJID_']").each(function () {
                        SXTPJ_ID.push($(this).val());
                    })
                    $("select[name='CameraAccessories_']").each(function () {
                        state_SXTPJ.push($(this).val());
                    })
                    $("input[name='CameraAccessoriesNumber_']").each(function () {
                        stateNum_SXTPJ.push($(this).val());
                    })
                    //数组转字符串
                    var Stringarr_SXTID = SXTPJ_ID.toString();
                    var Stringarr_box_SXTPJ = state_SXTPJ.toString();
                    var StringarrNum_box_SXTPJ = stateNum_SXTPJ.toString();
                    $("#CameraAccessoriesID").val(Stringarr_SXTID);
                    $("#CameraAccessories").val(Stringarr_box_SXTPJ);
                    $("#CameraAccessoriesNumber").val(StringarrNum_box_SXTPJ);
                    console.log("摄像头配件：ID" + Stringarr_SXTID + "名称：" + Stringarr_box_SXTPJ + "数量：" + StringarrNum_box_SXTPJ);

                    //【存储配件】
                    var CCPJ_ID = [];
                    var state_CCPJ = [];
                    var stateNum_CCPJ = [];
                    $("input[name='CCPJID_']").each(function () {
                        CCPJ_ID.push($(this).val());
                    })
                    $("select[name='StorageAccessories_']").each(function () {
                        state_CCPJ.push($(this).val());
                    })
                    $("input[name='StorageAccessoriesNumber_']").each(function () {
                        stateNum_CCPJ.push($(this).val());
                    })
                    //数组转字符串
                    var Stringarr_CCID = CCPJ_ID.toString();
                    var Stringarr_box_CCPJ = state_CCPJ.toString();
                    var StringarrNum_box_CCPJ = stateNum_CCPJ.toString();
                    $("#StorageAccessoriesID").val(Stringarr_CCID);
                    $("#StorageAccessories").val(Stringarr_box_CCPJ);
                    $("#StorageAccessoriesNumber").val(StringarrNum_box_CCPJ);
                    console.log("存储配件：ID" + Stringarr_CCID + "名称：" + Stringarr_box_CCPJ + "数量：" + StringarrNum_box_CCPJ);


                    //【结单时安装人不能为空】
                    var Stringarr_box_AZR = [];
                    $("select[name='InstallersPeople_']").each(function () {
                        Stringarr_box_AZR.push($(this).val());
                    })
                    //数组转字符串
                    var Stringarr_AZR = Stringarr_box_AZR.toString();
                    $("#InstallersPeople").val(Stringarr_AZR);
                    console.log("安装人：" + Stringarr_AZR);

                    //校验卫星定位装置模式：当设备名称不为空时，GpsDeviceMode 必填
                    var ckSimEquipment = $("#CKSimEquipment").val();
                    var gpsDeviceMode = $("#GpsDeviceMode").val();
                    if (ckSimEquipment != null && ckSimEquipment != "") {
                        if (gpsDeviceMode == null || gpsDeviceMode == "") {
                            app.f7.dialog.alert("设备名称不为空时，请选择卫星定位装置模式...");
                            return;
                        }
                    }

                    //客户付款情况
                    var HKFK = $("#CustomerPayment").val();
                    console.log("客户付款情况" + HKFK);
                    //校验是否收款
                    var dda = $("#CollectionOrNot").val();
                    var ddb = $("#AmountCollected").val();
                    var ddc = $("#UncollectedReason").val();
                    console.log("A" + dda);
                    console.log("B" + ddb);
                    console.log("C" + ddc);

                    //技服代收需要进行"金额"跟"原因"的校验
                    if (HKFK == "技服代收") {
                        if (dda == null) {
                            app.f7.dialog.alert("请选择是否收款");
                        }
                        else if (dda == "是" && (ddb == "" || ddb == 0)) {
                            //金额不可为空
                            app.f7.dialog.alert("金额不可为空...");
                        } else if (dda == "否" && ddc == "") {
                            //原因不可为空
                            app.f7.dialog.alert("未收款原因不可为空...");

                        } else if (Stringarr_AZR == "") {//校验安装人是否为空（为空不能保存）
                            app.f7.dialog.alert("请选择安装人员...");
                        } else {
                            var ajaxUrl = app.postUrl + 'APPInstall/UpSetOver';
                            app.f7.request({
                                url: ajaxUrl,
                                data: $("#InstallForm").serialize(),
                                method: "Post",
                                async: false,//必须要同步，而不是异步
                                error: function (xhr, status) {
                                    app.f7.alert(status);
                                },
                                success: function (data, status, xhr) {
                                    console.log(data);
                                    if (data > 0) {
                                        app.f7.dialog.alert("【" + ddr + "】" + "结单成功！");
                                        //修改成功后返回上级页面
                                        //------------修改成功后返回上级页面------------

                                        //将日期转换为时间戳
                                        var unixTimestamp = Date.parse(new Date(InstallTime));
                                        unixTimestamp = unixTimestamp / 1000;
                                        //带参数转跳
                                        app.mainView.router.navigate({
                                            name: 'InstallList',
                                            params: {
                                                Installlevel: Installlevel,
                                                Sameday: unixTimestamp
                                            },
                                        });
                                        //------------------------------------------------
                                    } else {
                                        app.f7.dialog.alert("结单失败!");//提示框
                                    }
                                }
                            });
                        }
                    } else {
                        //【不是技服代收时，只校验安装人员】

                        if (Stringarr_AZR == "") {//校验安装人是否为空（为空不能保存）
                            app.f7.dialog.alert("请选择安装人员...");
                        } else {
                            var ajaxUrl = app.postUrl + 'APPInstall/UpSetOver';
                            app.f7.request({
                                url: ajaxUrl,
                                data: $("#InstallForm").serialize(),
                                method: "Post",
                                async: false,//必须要同步，而不是异步
                                error: function (xhr, status) {
                                    app.f7.alert(status);
                                },
                                success: function (data, status, xhr) {
                                    console.log(data);
                                    if (data > 0) {
                                        app.f7.dialog.alert("【" + ddr + "】" + "结单成功！");
                                        //修改成功后返回上级页面
                                        //------------修改成功后返回上级页面------------

                                        //将日期转换为时间戳
                                        var unixTimestamp = Date.parse(new Date(InstallTime));
                                        unixTimestamp = unixTimestamp / 1000;
                                        //带参数转跳
                                        app.mainView.router.navigate({
                                            name: 'InstallList',
                                            params: {
                                                Installlevel: Installlevel,
                                                Sameday: unixTimestamp
                                            },
                                        });
                                        //------------------------------------------------
                                    } else {
                                        app.f7.dialog.alert("结单失败!");//提示框
                                    }
                                }
                            });
                        }
                    }



                },
                function () {
                    //点击取消时执行的代码
                    app.f7.dialog.alert('失败');
                    return;
                }
            );

        }
    }

    //(项目负责人)修改提交Edit
    function saveInstall(inputValues) {
        console.log("项目负责人进入修改事件-----------------------------");

        //校验卫星定位装置模式：当设备名称不为空时，GpsDeviceMode 必填
        var ckSimEquipment = $("#CKSimEquipment").val();
        var gpsDeviceMode = $("#GpsDeviceMode").val();
        if (ckSimEquipment != null && ckSimEquipment != "") {
            if (gpsDeviceMode == null || gpsDeviceMode == "") {
                app.f7.dialog.alert("设备名称不为空时，请选择卫星定位装置模式...");
                return;
            }
        }

        //【常规配件拼接】
        var CGPJ_ID = [];
        var state = [];
        var stateNum = [];
        $("input[name='CGPJID_']").each(function () {
            CGPJ_ID.push($(this).val());
        })
        $("select[name='RegularAccessories_']").each(function () {
            state.push($(this).val());
        })
        $("input[name='RegularAccessoriesNumber_']").each(function () {
            stateNum.push($(this).val());
        })
        //数组转字符串
        var Stringarr_ID = CGPJ_ID.toString();
        var Stringarr_box = state.toString();
        var StringarrNum_box = stateNum.toString();
        $("#RegularAccessoriesID").val(Stringarr_ID);
        $("#RegularAccessories").val(Stringarr_box);
        $("#RegularAccessoriesNumber").val(StringarrNum_box);
        console.log("常规配件：ID" + Stringarr_ID + "名称：" + Stringarr_box + "数量：" + StringarrNum_box);

        //【摄像头配件】
        var SXTPJ_ID = [];
        var state_SXTPJ = [];
        var stateNum_SXTPJ = [];
        $("input[name='SXTPJID_']").each(function () {
            SXTPJ_ID.push($(this).val());
        })
        $("select[name='CameraAccessories_']").each(function () {
            state_SXTPJ.push($(this).val());
        })
        $("input[name='CameraAccessoriesNumber_']").each(function () {
            stateNum_SXTPJ.push($(this).val());
        })
        //数组转字符串
        var Stringarr_SXTID = SXTPJ_ID.toString();
        var Stringarr_box_SXTPJ = state_SXTPJ.toString();
        var StringarrNum_box_SXTPJ = stateNum_SXTPJ.toString();
        $("#CameraAccessoriesID").val(Stringarr_SXTID);
        $("#CameraAccessories").val(Stringarr_box_SXTPJ);
        $("#CameraAccessoriesNumber").val(StringarrNum_box_SXTPJ);
        console.log("摄像头配件：ID" + Stringarr_SXTID + "名称：" + Stringarr_box_SXTPJ + "数量：" + StringarrNum_box_SXTPJ);

        //【存储配件】
        var CCPJ_ID = [];
        var state_CCPJ = [];
        var stateNum_CCPJ = [];
        $("input[name='CCPJID_']").each(function () {
            CCPJ_ID.push($(this).val());
        })
        $("select[name='StorageAccessories_']").each(function () {
            state_CCPJ.push($(this).val());
        })
        $("input[name='StorageAccessoriesNumber_']").each(function () {
            stateNum_CCPJ.push($(this).val());
        })
        //数组转字符串
        var Stringarr_CCID = CCPJ_ID.toString();
        var Stringarr_box_CCPJ = state_CCPJ.toString();
        var StringarrNum_box_CCPJ = stateNum_CCPJ.toString();
        $("#StorageAccessoriesID").val(Stringarr_CCID);
        $("#StorageAccessories").val(Stringarr_box_CCPJ);
        $("#StorageAccessoriesNumber").val(StringarrNum_box_CCPJ);
        console.log("存储配件：ID" + Stringarr_CCID + "名称：" + Stringarr_box_CCPJ + "数量：" + StringarrNum_box_CCPJ);

        //【安装人】
        var Stringarr_box_AZR = [];
        $("select[name='InstallersPeople_']").each(function () {
            Stringarr_box_AZR.push($(this).val());
        })
        //数组转字符串
        var Stringarr_AZR = Stringarr_box_AZR.toString();
        $("#InstallersPeople").val(Stringarr_AZR);
        console.log("安装人：" + Stringarr_AZR);

        //客户付款情况
        var HKFK = $("#CustomerPayment").val();
        console.log("客户付款情况" + HKFK);
        //校验是否收款
        var dda = $("#CollectionOrNot").val();
        var ddb = $("#AmountCollected").val();
        var ddc = $("#UncollectedReason").val();
        console.log("A" + dda);
        console.log("B" + ddb);
        console.log("C" + ddc);

        //技服代收需要进行“金额”跟“原因”的校验
        if (HKFK == "技服代收") {
            if (dda == null) {
                app.f7.dialog.alert("请选择是否收款");
            }
            else if (dda == "是" && (ddb == "" || ddb == 0)) {
                //金额不可为空
                app.f7.dialog.alert("金额不可为空...");
            } else if (dda == "否" && ddc == "") {
                //原因不可为空
                app.f7.dialog.alert("未收款原因不可为空...");

            } else {

                //取到form表单的数据
                console.log("取到表单数据:" + $("#InstallForm").serialize());
                var ajaxUrl = app.postUrl + 'APPInstall/UpdataCKSimInfo';
                app.f7.request({
                    url: ajaxUrl,
                    data: $("#InstallForm").serialize(),
                    method: "Post",
                    async: false,//必须要同步，而不是异步
                    error: function (xhr, status) {
                        app.f7.dialog.alert(status);
                    },
                    success: function (data, status, xhr) {
                        console.log("项目负责人修改成功" + data);
                        if (data > 0) {
                            app.f7.dialog.alert("修改成功!");//提示框

                            //------------修改成功后返回上级页面------------
                            //将日期转换为时间戳
                            var unixTimestamp = Date.parse(new Date(InstallTime));
                            unixTimestamp = unixTimestamp / 1000;
                            //带参数转跳
                            app.mainView.router.navigate({
                                name: 'InstallList',
                                params: {
                                    Installlevel: Installlevel,
                                    Sameday: unixTimestamp
                                },
                            });
                            //------------------------------------------------
                        } else {
                            app.f7.dialog.alert("修改失败!");//提示框
                        }
                    }
                });

            }
        } else {//不需要校验
            //取到form表单的数据
            console.log("取到表单数据:" + $("#InstallForm").serialize());
            var ajaxUrl = app.postUrl + 'APPInstall/UpdataCKSimInfo';
            app.f7.request({
                url: ajaxUrl,
                data: $("#InstallForm").serialize(),
                method: "Post",
                async: false,//必须要同步，而不是异步
                error: function (xhr, status) {
                    app.f7.dialog.alert(status);
                },
                success: function (data, status, xhr) {
                    console.log("项目负责人修改成功" + data);

                    if (data > 0) {
                        app.f7.dialog.alert("修改成功!");//提示框

                        //------------修改成功后返回上级页面------------
                        //将日期转换为时间戳
                        var unixTimestamp = Date.parse(new Date(InstallTime));
                        unixTimestamp = unixTimestamp / 1000;
                        //带参数转跳
                        app.mainView.router.navigate({
                            name: 'InstallList',
                            params: {
                                Installlevel: Installlevel,
                                Sameday: unixTimestamp
                            },
                        });
                        //------------------------------------------------
                    } else {
                        app.f7.dialog.alert("修改失败!");//提示框
                    }
                }
            });
        }
    }

    //(技服)修改提交Edit
    function JFsaveInstall() {
        console.log("技服进入修改事件-----------------------------");

        //【常规配件拼接】
        var CGPJ_ID = [];
        var state = [];
        var stateNum = [];
        $("input[name='CGPJID_']").each(function () {
            CGPJ_ID.push($(this).val());
        })
        $("select[name='RegularAccessories_']").each(function () {
            state.push($(this).val());
        })
        $("input[name='RegularAccessoriesNumber_']").each(function () {
            stateNum.push($(this).val());
        })
        //数组转字符串
        var Stringarr_ID = CGPJ_ID.toString();
        var Stringarr_box = state.toString();
        var StringarrNum_box = stateNum.toString();
        $("#RegularAccessoriesID").val(Stringarr_ID);
        $("#RegularAccessories").val(Stringarr_box);
        $("#RegularAccessoriesNumber").val(StringarrNum_box);
        console.log("常规配件：ID" + Stringarr_ID + "名称：" + Stringarr_box + "数量：" + StringarrNum_box);

        //【摄像头配件】
        var SXTPJ_ID = [];
        var state_SXTPJ = [];
        var stateNum_SXTPJ = [];
        $("input[name='SXTPJID_']").each(function () {
            SXTPJ_ID.push($(this).val());
        })
        $("select[name='CameraAccessories_']").each(function () {
            state_SXTPJ.push($(this).val());
        })
        $("input[name='CameraAccessoriesNumber_']").each(function () {
            stateNum_SXTPJ.push($(this).val());
        })
        //数组转字符串
        var Stringarr_SXTID = SXTPJ_ID.toString();
        var Stringarr_box_SXTPJ = state_SXTPJ.toString();
        var StringarrNum_box_SXTPJ = stateNum_SXTPJ.toString();
        $("#CameraAccessoriesID").val(Stringarr_SXTID);
        $("#CameraAccessories").val(Stringarr_box_SXTPJ);
        $("#CameraAccessoriesNumber").val(StringarrNum_box_SXTPJ);
        console.log("摄像头配件：ID" + Stringarr_SXTID + "名称：" + Stringarr_box_SXTPJ + "数量：" + StringarrNum_box_SXTPJ);

        //【存储配件】
        var CCPJ_ID = [];
        var state_CCPJ = [];
        var stateNum_CCPJ = [];
        $("input[name='CCPJID_']").each(function () {
            CCPJ_ID.push($(this).val());
        })
        $("select[name='StorageAccessories_']").each(function () {
            state_CCPJ.push($(this).val());
        })
        $("input[name='StorageAccessoriesNumber_']").each(function () {
            stateNum_CCPJ.push($(this).val());
        })
        //数组转字符串
        var Stringarr_CCID = CCPJ_ID.toString();
        var Stringarr_box_CCPJ = state_CCPJ.toString();
        var StringarrNum_box_CCPJ = stateNum_CCPJ.toString();
        $("#StorageAccessoriesID").val(Stringarr_CCID);
        $("#StorageAccessories").val(Stringarr_box_CCPJ);
        $("#StorageAccessoriesNumber").val(StringarrNum_box_CCPJ);
        console.log("存储配件：ID" + Stringarr_CCID + "名称：" + Stringarr_box_CCPJ + "数量：" + StringarrNum_box_CCPJ);


        //【安装人】
        var Stringarr_box_AZR = [];
        $("select[name='InstallersPeople_']").each(function () {
            Stringarr_box_AZR.push($(this).val());
        })
        //数组转字符串
        var Stringarr_AZR = Stringarr_box_AZR.toString();
        $("#InstallersPeople").val(Stringarr_AZR);
        console.log("安装人：" + Stringarr_AZR);

        //校验卫星定位装置模式：当设备名称不为空时，GpsDeviceMode 必填
        var ckSimEquipment = $("#CKSimEquipment").val();
        var gpsDeviceMode = $("#GpsDeviceMode").val();
        if (ckSimEquipment != null && ckSimEquipment != "") {
            if (gpsDeviceMode == null || gpsDeviceMode == "") {
                app.f7.dialog.alert("设备名称不为空时，请选择卫星定位装置模式...");
                return;
            }
        }

        //客户付款情况
        var HKFK = $("#CustomerPayment").val();
        console.log("客户付款情况" + HKFK);
        //校验是否收款
        var dda = $("#CollectionOrNot").val();
        var ddb = $("#AmountCollected").val();
        var ddc = $("#UncollectedReason").val();
        console.log("A" + dda);
        console.log("B" + ddb);
        console.log("C" + ddc);

        //技服代收需要进行"金额"跟"原因"的校验
        if (HKFK == "技服代收") {
            if (dda == null) {
                app.f7.dialog.alert("请选择是否收款");
            }
            else if (dda == "是" && (ddb == "" || ddb == 0)) {
                //金额不可为空
                app.f7.dialog.alert("金额不可为空...");
            } else if (dda == "否" && ddc == "") {
                //原因不可为空
                app.f7.dialog.alert("未收款原因不可为空...");

            } else {

                //取到form表单的数据
                console.log("取到表单数据:" + $("#InstallForm").serialize());
                var ajaxUrl = app.postUrl + 'APPInstall/UpdataCKSimInfo';
                app.f7.request({
                    url: ajaxUrl,
                    data: $("#InstallForm").serialize(),
                    method: "Post",
                    async: false,//必须要同步，而不是异步
                    error: function (xhr, status) {
                        app.f7.dialog.alert(status);
                    },
                    success: function (data, status, xhr) {
                        console.log("修改成功" + data);

                        if (data > 0) {
                            app.f7.dialog.alert("修改成功!");//提示框

                            //------------修改成功后返回上级页面------------
                            //将日期转换为时间戳
                            var unixTimestamp = Date.parse(new Date(InstallTime));
                            unixTimestamp = unixTimestamp / 1000;
                            //带参数转跳
                            app.mainView.router.navigate({
                                name: 'InstallList',
                                params: {
                                    Installlevel: Installlevel,
                                    Sameday: unixTimestamp
                                },
                            });
                            //------------------------------------------------
                        } else {
                            app.f7.dialog.alert("修改失败!");//提示框
                        }
                    }
                });

            }
        } else {//不需要校验
            //取到form表单的数据
            console.log("取到表单数据:" + $("#InstallForm").serialize());
            var ajaxUrl = app.postUrl + 'APPInstall/UpdataCKSimInfo';
            app.f7.request({
                url: ajaxUrl,
                data: $("#InstallForm").serialize(),
                method: "Post",
                async: false,//必须要同步，而不是异步
                error: function (xhr, status) {
                    app.f7.dialog.alert(status);
                },
                success: function (data, status, xhr) {
                    console.log("项目负责人修改成功" + data);

                    if (data > 0) {
                        app.f7.dialog.alert("修改成功!");//提示框

                        //------------修改成功后返回上级页面------------
                        //将日期转换为时间戳
                        var unixTimestamp = Date.parse(new Date(InstallTime));
                        unixTimestamp = unixTimestamp / 1000;
                        //带参数转跳
                        app.mainView.router.navigate({
                            name: 'InstallList',
                            params: {
                                Installlevel: Installlevel,
                                Sameday: unixTimestamp
                            },
                        });
                        //------------------------------------------------
                    } else {
                        app.f7.dialog.alert("修改失败!");//提示框
                    }
                }
            });
        }
    }

    //左上角返回按钮（自定义按钮）:返回【安装列表】
    function BackToList() {
        console.log("点击返回安装列表");
        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(InstallTime));
        unixTimestamp = unixTimestamp / 1000;
        //带参数转跳
        app.mainView.router.navigate({
            name: 'InstallList',
            params: {
                Installlevel: String(Installlevel),
                Sameday: unixTimestamp
            },
        });
    }

    //将数据返回
    return {
        init: init
    };
});