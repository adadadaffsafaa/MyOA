define(["app", "js/HistoryMaintainDataHome/HistoryMaintainDataHomeView", "jquery"], function (app, HistoryMaintainDataHomeView, $) {

    //定义点击
    var bindings = [
        //历史安装任务查询按钮
        {
            element: '.SelectAZBtn',
            event: 'click',
            handler: GetHistoryInstallList
        },
        //历史维护任务查询按钮
        {
            element: '.SelectBtn',
            event: 'click',
            handler: GetHistoryMaintainDataList
        }
    ];

    //设置DOm7
    var $$ = Dom7;

    //初始化
    function init(query) {
        console.log("历史任务");
        console.log("_______________Controller______________");

        var XJUserInfo = getUserInfo();
        //var Motorcadeinfo = getMotorcadeinfo();
        //var Carinfo = getCarinfo();

        HistoryMaintainDataHomeView.render({
            bindings: bindings,//调用点击事件
            userId: app.userId,
            XJUserInfo: JSON.parse(XJUserInfo),
            //Motorcadeinfo: JSON.parse(Motorcadeinfo),
            //Carinfo: JSON.parse(Carinfo),
        });

        //创建一个安装历史时间控件
        //var alendarRange_ = app.f7.calendar.create({
        //    inputEl: '#demo-calendar-range-AZ',//父视图inputEl
        //    rangePicker: true,//范围选择
        //});
        var alendarRange_ = app.f7.calendar.create({
            inputEl: '#demo-calendar-range-AZ',
            openIn: 'customModal',
            header: true,
            footer: true,
            headerPlaceholder: '选择日期',
            toolbarCloseText: '完成',
            rangePicker: true,//范围选择
        });

        //创建一个维护历史时间控件
        //var alendarRange = app.f7.calendar.create({
        //    inputEl: '#demo-calendar-range',//父视图inputEl
        //    rangePicker: true,//范围选择
        //});
        var alendarRange = app.f7.calendar.create({
            inputEl: '#demo-calendar-range',
            openIn: 'customModal',
            header: true,
            footer: true,
            headerPlaceholder: '选择日期',
            toolbarCloseText: '完成',
            rangePicker: true,//范围选择
        });

        //额客户下拉框选中关闭之后触发:close
        $(".smart-client-select").on('smartselect:close', function () {
            //每次都先清空
            $("#MotorcadeInfo").empty();
            console.log('客户关闭触发close');
            //如果需要访问创建的Smart Select实例，则可以使用app.smartSelect.getapp方法：
            var smartSelect = app.f7.smartSelect.get('.smart-client-select');
            //返回智能选择值
            console.log(smartSelect.getValue());
            var CUSTOMER_ID = smartSelect.getValue()
            if (CUSTOMER_ID != "") {
                //客户不为空时，查询客户下的车队
                console.log("不空");
                console.log("点击车队!" + CUSTOMER_ID);

                var ajaxUrl = app.postUrl + 'APPHistoryMaintainData/GetMotoecadeIndoID?id=' + CUSTOMER_ID;
                app.f7.request({
                    url: ajaxUrl,
                    method: "Post",
                    async: false,//必须要同步，而不是异步
                    success: function (data, status, xhr) {
                        console.log("输出:" + JSON.parse(data));
                        $("#MotorcadeInfo").append("<option value=null select='select'>-请选择-</option>");
                        for (var k in JSON.parse(data)) {
                            //console.log(JSON.parse(data)[k]["id"]);
                            //console.log(JSON.parse(data)[k]["value"]);
                            $("#MotorcadeInfo").append("<option value='" + JSON.parse(data)[k]["id"] + "'>" + JSON.parse(data)[k]["value"] + "</option>");
                        }
                    }
                });
            } else {
                //客户为空时，查询所有
                console.log("空");
                var ajaxUrl_ = app.postUrl + 'APPHistoryMaintainData/GetMotorcadeinfo';
                app.f7.request({
                    url: ajaxUrl_,
                    method: "Post",
                    async: false,//必须要同步，而不是异步
                    success: function (data, status, xhr) {
                        //console.log(JSON.parse(data));
                        $("#MotorcadeInfo").append("<option value=null select='select'>-请选择-</option>");
                        for (var k in JSON.parse(data)) {
                            //console.log(JSON.parse(data)[k]["id"]);
                            //console.log(JSON.parse(data)[k]["value"]);
                            $("#MotorcadeInfo").append("<option value='" + JSON.parse(data)[k]["id"] + "'>" + JSON.parse(data)[k]["value"] + "</option>");
                        }
                    }
                });
            }
        });

        //车队下拉框选中关闭之后触发
        $(".smart-motorcade-select").on('smartselect:close', function () {
            console.log('车队关闭触发close');
            $("#car").empty();
            var smartSelect = app.f7.smartSelect.get('.smart-motorcade-select');
            //返回智能选择值
            console.log(smartSelect.getValue());
            var MOTORCADE_ID = smartSelect.getValue()
            //if (MOTORCADE_ID != "") {

            //    //客户不为空时，查询客户下的车队
            //    alert("不空");
            //    console.log("点击车队!" + MOTORCADE_ID);

            //    var ajaxUrl = app.postUrl + 'APPHistoryMaintainData/GetCarID?id=' + MOTORCADE_ID;
            //    app.f7.request({
            //        url: ajaxUrl,
            //        method: "Post",
            //        async: false,//必须要同步，而不是异步
            //        success: function (data, status, xhr) {
            //            //console.log(JSON.parse(data));
            //            $("#car").append("<option value=null select='select'>-请选择-</option>");
            //            for (var k in JSON.parse(data)) {

            //                $("#car").append("<option value='" + JSON.parse(data)[k]["id"] + "'>" + JSON.parse(data)[k]["value"] + "</option>");
            //            }
            //        }
            //    });

            //} else {
            //客户为空时，查询所有
            alert("空");
            var ajaxUrl_ = app.postUrl + 'APPHistoryMaintainData/GetCarinfo';
            app.f7.request({
                url: ajaxUrl_,
                method: "Post",
                async: false,//必须要同步，而不是异步
                success: function (data, status, xhr) {
                    //console.log(JSON.parse(data));
                    $("#car").append("<option value=null select='select'>-请选择-</option>");
                    for (var k in JSON.parse(data)) {

                        $("#car").append("<option value='" + JSON.parse(data)[k]["id"] + "'>" + JSON.parse(data)[k]["value"] + "</option>");
                    }
                }
            });
            //}
        });

    }

    //-------------下拉框数据加载-------------
    //获取客户
    function getUserInfo() {
        var GetValue = "";//
        var ajaxUrl = app.postUrl + 'APPHistoryMaintainData/GetXJUser';
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log(JSON.parse(data));
                GetValue = data;
            }
        });
        return GetValue;
    }

    //获取车队
    //function getMotorcadeinfo() {
    //    var GetValue = "";//
    //    var ajaxUrl = app.postUrl + 'APPHistoryMaintainData/GetMotorcadeinfo';
    //    app.f7.request({
    //        url: ajaxUrl,
    //        method: "Post",
    //        async: false,//必须要同步，而不是异步
    //        success: function (data, status, xhr) {
    //            //console.log(JSON.parse(data));
    //            GetValue = data;
    //        }
    //    });
    //    //console.log("获取车队:" + GetValue);
    //    return GetValue;
    //}

    //获取车辆
    //function getCarinfo() {
    //    var GetValue = "";//
    //    var ajaxUrl = app.postUrl + 'APPHistoryMaintainData/GetCarinfo';
    //    app.f7.request({
    //        url: ajaxUrl,
    //        method: "Post",
    //        async: false,//必须要同步，而不是异步
    //        success: function (data, status, xhr) {
    //            //console.log(JSON.parse(data));
    //            GetValue = data;
    //        }
    //    });
    //    //console.log("获取车辆:" + GetValue);
    //    return GetValue;
    //}

    //-------------查询-点击事件-------------
    //安装历史
    function GetHistoryInstallList() {
        //alert("loding...");
        var time_ = $("#demo-calendar-range-AZ").val();
        console.log(time_);

        //当时间不为空时，进行分割
        if (time_ != "") {
            var str = [];
            str = time_.split('-');

            var fff = str[0];
            //转化为时间戳后进行赋值
            var unixTimestamp = Date.parse(new Date(fff));
            unixTimestamp = unixTimestamp / 1000;
            //var timestamp = 
            $("#StartTime_AZ").val(unixTimestamp);

            var ffff = str[1];
            if (ffff != undefined) {
                var unixTimestamp = Date.parse(new Date(ffff));
                unixTimestamp = unixTimestamp / 1000;
                $("#EndTime_AZ").val(unixTimestamp);
            }
        } else {
            if (!confirm("没有选择日期范围将默认查询前3天安装任务，确定继续查询？")) {
                return false;
            }
        }

        var timeStart_ = $("#StartTime_AZ").val();
        var timeEnd_ = $("#EndTime_AZ").val();
        console.log("时间..." + timeStart_);
        console.log("时间..." + timeEnd_);

        //带参数转跳
        app.mainView.router.navigate({
            name: 'HistoryInstallList',
            params: {
                id: app.user.id,
                timeStart: timeStart_,
                timeEnd: timeEnd_,
            },
        });
    }

    //维护历史
    function GetHistoryMaintainDataList() {
        var time_ = $("#demo-calendar-range").val();
        console.log(time_);
        var CostomerName_ = $("#CostomerName option:selected").val();
        var MotorcadeName_ = $("#MotorcadeInfo option:selected").val();
        var CarNum_ = $("#car option:selected").val();


        if (time_ != "") {
            var str = [];
            str = time_.split('-');

            var fff = str[0];
            //转化为时间戳后进行赋值
            var unixTimestamp = Date.parse(new Date(fff));
            unixTimestamp = unixTimestamp / 1000;
            //var timestamp = 
            $("#StartTime").val(unixTimestamp);

            var ffff = str[1];
            if (ffff != undefined) {
                var unixTimestamp = Date.parse(new Date(ffff));
                unixTimestamp = unixTimestamp / 1000;
                $("#EndTime").val(unixTimestamp);
            }
        }


        var timeStart_ = $("#StartTime").val();
        var timeEnd_ = $("#EndTime").val();
        console.log("时间..." + timeStart_);
        console.log("时间..." + timeEnd_);
        console.log(CostomerName_ + "," + MotorcadeName_ + "," + CarNum_);

        //带参数转跳
        app.mainView.router.navigate({
            name: 'HistoryMaintainDataHomeList',
            params: {
                id: app.user.id,
                timeStart: timeStart_,
                timeEnd: timeEnd_,
                CostomerName: CostomerName_,
                MotorcadeName: MotorcadeName_,
                CarNum: CarNum_
            },
        });
    }




    //将数据返回
    return {
        init: init
    };
});