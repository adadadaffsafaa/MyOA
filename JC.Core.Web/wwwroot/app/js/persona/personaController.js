define(["app", "js/persona/personaView", "jquery"], function (app, personaView, $) {

    //定义点击
    var bindings = [
        //安装任务-立即
        {
            element: '.item-link-AZLIJI',
            event: 'click',
            handler: GetInstallList
        },
        //安装任务-常规
        {
            element: '.item-link-AZCG',
            event: 'click',
            handler: GetInstallList_CG
        },
        //安装任务-历史未安装
        {
            element: '.item-link-unFinishedInstall',
            event: 'click',
            handler: GetInstallList_unFinished
        },
        //异常汇总-安装
        {
            element: '.item-link-InstallAbnormal',
            event: 'click',
            handler: BtnInstallAbnormal
        },
        //维护任务-立即
        {
            element: '.item-link-LIJI',
            event: 'click',
            handler: BtnLIJI
        },
        ////维护任务-当天
        //{
        //    element: '.item-link-DANGTIAN',
        //    event: 'click',
        //    handler: BtnDANGTIAN
        //},
        //维护任务-常规
        {
            element: '.item-link-CHANGGUI',
            event: 'click',
            handler: BtnCHANGGUI
        },
        //维护任务-历史未维护
        {
            element: '.item-link-unFinishedMaintain',
            event: 'click',
            handler: unFinishedMaintain
        },
        //异常汇总-维护
        {
            element: '.item-link-YICHANGWEIHU',
            event: 'click',
            handler: BtnYICHANGWEIHU
        },
        //完成情况-维护
        {
            element: '.item-link-WANCHENG',
            event: 'click',
            handler: BtnWANCHENGQINGKWEIHU
        },
        //完成情况-安装结单
        {
            element: '.item-link-AZJD',
            event: 'click',
            handler: BtnANZHUANGJIEDAN
        },
        //完成情况-安装结单
        {
            element: '.translate',
            event: 'click',
            handler: Translate
        },
    ];

    //设置DOm7
    var $$ = Dom7;

    var changeModel = "区域模式";

    //初始化
    function init(query) {
        changeModel = "区域模式";
        //console.log("维护任务初始化");
        var TimeNow = GetTime();//获取当前日期
        var SHIJIANCHUO = GetTimeSHJIANCHUO();//日期转换时间戳
        var Title = $("#Title").text("【" + TimeNow + "】" + "任务");
        var InstallLIJISum = GetInstallGroupByList(TimeNow);//当天安装单任务
        var jsonvalue = GetMaintainTask(TimeNow);
        var GetMaintainZFDta = GetMaintainZF(app.user.id);
        var GetInstallAbnormalSum_ = GetInstallAbnormalSum(app.user.id);
        var GetAbnormalSum_ = GetAbnormalSum(app.user.id, TimeNow);
        var GetCompletedMaintain_ = GetCompletedMaintain(app.user.id, TimeNow);
        var InstallStatement = GetInstallStatement(TimeNow);//当天【已结单】安装单任务
        var InstallAreaSum = GetInstallAreaSum(TimeNow, app.user.id);//当前日期区域内安装任务
        var MaintainAreaSum = GetMaintainAreaSum(TimeNow, app.user.id);//当前日期区域内维护任务

        personaView.render({
            InstallLIJISum: InstallLIJISum,
			InstallStatement:InstallStatement,//安装已结单
            jsonvalue: jsonvalue,
            bindings: bindings,//调用点击事件
            list: GetMaintainZFDta,
            userId: app.userId,
            InstallAbnormalSum: GetInstallAbnormalSum_,
            AbnormalSum: GetAbnormalSum_,
            CompletedMaintain: GetCompletedMaintain_,
            time: TimeNow,
            shijianchuo: SHIJIANCHUO,
            installAreaSum: JSON.parse(InstallAreaSum),
            maintainAreaSum: JSON.parse(MaintainAreaSum),
            changeModel: changeModel,
        });

        //调用时间控件
        selectTime(TimeNow);

    }

    //切换模式
    function Translate() {
        var Model = $("#changeModel").text();
        if (Model == "区域模式") {
            changeModel = "分类模式";
        } else {
            changeModel = "区域模式";
        }

        renderList();
    }

    //封装好的时间选择事件
    function selectTime (time="1") {
        var alendarRange = app.f7.calendar.create({
            inputEl: '#SamedayTime',
            openIn: 'customModal',
            header: true,
            footer: true,
            headerPlaceholder: '选择日期',
            toolbarCloseText: '完成',
            rangePicker: false,//范围选择
            //dateFormat: 'MM dd yyyy',
            on: {
                //时间框关闭时触发
                close: function () {
                    console.log("时间框关闭时触发。");
                    if (time = "1") {
                        renderList();
                    } else {
                        renderList(time)
                    }
                    selectTime();
                }
            },
        });
    }

    //封装的追加渲染
    function renderList(e ="1") {
        var ddd = AZRW();
        var dda = WHRW();
        var ddb = YCHZ();
        var ddc = WCQK();
        
        var AfterTimeRIQI = GetAfterRQ();//选择后的日期
        var AfterTime = GetAfterTime();//选择后的时间戳

        if (e == "1") {
            e = AfterTimeRIQI;
        }

        var Title = $("#Title").text("【" + AfterTimeRIQI + "】" + "任务");
        var InstallLIJISum = GetInstallGroupByList(e);
        var jsonvalue = GetMaintainTask(AfterTimeRIQI);
        var GetMaintainZFDta = GetMaintainZF(app.user.id);//获得组员
        var GetInstallAbnormalSum_ = GetInstallAbnormalSum(app.user.id);
        var GetAbnormalSum_ = GetAbnormalSum(app.user.id, AfterTimeRIQI);
        var GetCompletedMaintain_ = GetCompletedMaintain(app.user.id, AfterTimeRIQI);
        var InstallStatement = GetInstallStatement(AfterTimeRIQI);//当天【已结单】安装单任务
        var InstallAreaSum = GetInstallAreaSum(AfterTimeRIQI, app.user.id);//查找日期区域内安装任务
        var MaintainAreaSum = GetMaintainAreaSum(AfterTimeRIQI, app.user.id);//查找日期区域内维护任务

        //追加渲染
        personaView.renderList({
            InstallLIJISum: InstallLIJISum,
            InstallStatement: InstallStatement,//安装已结单
            jsonvalue: jsonvalue,
            bindings: bindings,//调用点击事件
            list: GetMaintainZFDta,
            userId: app.userId,
            InstallAbnormalSum: GetInstallAbnormalSum_,
            AbnormalSum: GetAbnormalSum_,
            CompletedMaintain: GetCompletedMaintain_,
            time: AfterTimeRIQI,
            shijianchuo: AfterTime,
            installAreaSum: JSON.parse(InstallAreaSum),
            maintainAreaSum: JSON.parse(MaintainAreaSum),
            changeModel: changeModel,
        });

        //可以重复使用
        var alendarRange = app.f7.calendar.create({
            inputEl: '#SamedayTime',
            openIn: 'customModal',
            header: true,
            footer: true,
            headerPlaceholder: '选择日期',
            toolbarCloseText: '完成',
            rangePicker: false,//范围选择
            //dateFormat: 'MM dd yyyy',
            on: {
                //时间框关闭时触发
                close: function () {
                    console.log("时间框关闭时触发。");

                    renderList();
                }
            },
        });
    }

    
     //----------区域显示初始化时加载数据-------------
    //查询区域安装任务
    function GetInstallAreaSum(time, userId) {
        var maintainArea = ""
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallAreaSum?Time_=' + time + "&UserID=" + userId;//;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("区域信息:" + JSON.parse(data));
                maintainArea = data;
            }
        });

        return maintainArea;
    }

    //查询区域维护任务
    function GetMaintainAreaSum(time,userId) {
        var maintainArea = ""
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintainAreaSum?Time_=' + time + "&UserID=" + userId;//;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("区域信息:" + JSON.parse(data));
                maintainArea  = data;
            }
        });

        return maintainArea;
    }




    //----------初始化时加载数据-------------
    //获取安装任务【登录用户】的安装单
    function GetInstallGroupByList(Sameday) {
        //console.log("获取维护任务");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallGroupByList?Time_=' + Sameday + "&UserID=" + app.user.id;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                GetValue = data;

            }
        });
        return GetValue;
    }

	//获取【已结单】【登录用户】的安装单
	function GetInstallStatement(Sameday) {
	    //console.log("获取【已结单】安装单");
	    //F7跨域调用接口写法
	    var GetValue = "";//定义一个变量用来接收接口返回的结果值
	    var ajaxUrl = app.postUrl + 'APPInstall/GetInstallStatement?Time_=' + Sameday + "&UserID=" + app.user.id;//定义接口Ip
	    app.f7.request({
	        url: ajaxUrl,
	        method: "Post",
	        async: false,//必须要同步，而不是异步
	        success: function (data, status, xhr) {
	            GetValue = data;
	
	        }
	    });
	    return GetValue;
    }

    //获取当前【登录用户】的【异常】安装单
    function GetInstallAbnormalSum(userId) {
        //console.log("异常汇总方法"+userId+"|"+Sameday);
        var GetValue = "";
        var ajaxUrl = app.postUrl + 'AppInstall/InstallAbnormalSum?UserID='+ app.user.id;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("异常汇总数量:" + data);
                GetValue = data;
            }
        });
        return GetValue;
    }

    //获取维护任务【登录用户】的维护单
    function GetMaintainTask(Sameday) {
        //console.log("获取维护任务");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintainTask?Time_=' + Sameday + "&UserID=" + app.user.id;//定义接口Ip
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("测试返回值:" + data);

                GetValue = data;

            }
        });
        return GetValue;
    }

    //获取当前【登录用户】的【异常】维护单
    function GetAbnormalSum(userId, Sameday) {
        //console.log("异常汇总方法"+userId+"|"+Sameday);
        var GetValue = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/AbnormalSum?Time_=' + Sameday + "&UserID=" + app.user.id;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("异常汇总数量:" + data);
                GetValue = data;
            }
        });
        return GetValue;
    }

    //获取当前【登录用户】的【已完成】维护单
    function GetCompletedMaintain(userId, Sameday) {
        //console.log("已完成情况"+userId+"|"+Sameday);
        var GetValue = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/CompletedMaintainSum?Time_=' + Sameday + "&UserID=" + app.user.id;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("已完成总数量:" + data);
                GetValue = data;
            }
        });
        return GetValue;
    }

    //获得当前登录用户，判断是否是技服组长，技服组长可见自己一个区域的组员，专员下没有组员
    function GetMaintainZF(UserID) {
        var GetList = ""
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintainZF?UserID=' + UserID;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("当前用户信息:" + data);
                var data_ = JSON.parse(data)

                console.log("id:" + data_.id);
                console.log("真实姓名:" + data_.realName);
                console.log("岗位:" + data_.postName);
                console.log("技服区域:" + data_.jfArea);

                //判断岗位，【超级管理员】可以看到全部技服，【技服管理员】可以看到全部技服人员，【技服组长】可以看到区域下的技服成员
                if (data_.realName == "超级管理员" || data_.postName == "技服管理员" || data_.postName == "技服组长" || data_.postName == "技服专员") {
                    //查询关联下的用户
                    var ajaxUrl_ = app.postUrl + 'AppMaintainData/GetMaintain?realName=' + data_.realName + "&postName=" + data_.postName + "&jfArea=" + data_.jfArea;
                    app.f7.request({
                        url: ajaxUrl_,
                        method: "Post",
                        async: false,//必须要同步，而不是异步
                        success: function (data, status, xhr) {
                            //console.log("查询关联下的用户:" +JSON.parse(data));
                            GetList = data;
                            //console.log("成员:"+data);
                        }
                    });
                } else {
                    //当前用户不为技服时
                    app.f7.dialog.alert("当前用户不为技服人员!");//提示框
                }

            }
        });
        return GetList;
    }

    //js初始化加载默认为当前日期
    function GetTime() {
        console.log("获取当前日期");
        var NowTime = new Date();
        var ddt = NowTime.toLocaleDateString();//获取当前日期
        console.log(ddt);
        return ddt;
    }
    //js初始化加载将日期换算成时间戳
    function GetTimeSHJIANCHUO() {
        console.log("获取当前日期时间戳");
        var NowTime = new Date();
        var ddt = NowTime.toLocaleDateString();//获取当前日期
        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddt));
        unixTimestamp = unixTimestamp / 1000;
        console.log("时间戳" + unixTimestamp);
        return unixTimestamp;
    }


    //选择时间后的日期
    function GetAfterRQ() {
        var ddd = $('#SamedayTime').val();
        console.log("选择后日期" + ddd);
        return ddd;
    }
    //选择时间后的日期转换为时间戳
    function GetAfterTime() {
        var ddd = $('#SamedayTime').val();
        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("选择后时间戳" + unixTimestamp);
        return unixTimestamp;
    }

    //----------根据日期加载任务点击事件-------------
    //安装任务
    function AZRW() {
        var ddd = $('#SamedayTime').val();
        $("#Title").text("【" + ddd + "】" + "任务");
        //console.log("当前日期" + ddd);
        var data = GetInstallGroupByList(ddd);

        var a = data.replace("\"", "").replace("\"", "");//去掉双引号
        var strs = new Array(); //定义一数组 
        strs = a.split(","); //字符分割 
        for (i = 0; i < a.length; i++) {
            console.log("【安装任务】:" + strs[0] + "," + strs[1]);
            $("#AZLIJI").text(strs[0]);
            $("#AZCG").text(strs[1]);
            $("#unFinishedInstall").text(strs[2]);
        }
    }
    //维护任务
    function WHRW() {
        var ddd = $('#SamedayTime').val();
        //console.log("当前日期" + ddd);
        var data = GetMaintainTask(ddd);

        var a = data.replace("\"", "").replace("\"", "");//去掉双引号
        var strs = new Array(); //定义一数组 
        strs = a.split(","); //字符分割 
        for (i = 0; i < a.length; i++) {
            console.log("【维护任务】:" + strs[0] + "," + strs[1] + "," + strs[2]);
            $("#LIJI").text(strs[0]);
            //$("#DANGTIAN").text(strs[1]);
            $("#CHANGGUI").text(strs[1]);
            $("#unFinishedMaintain").text(strs[2]);
        }
    }
    //异常汇总
    function YCHZ() {
        var ddd = $('#SamedayTime').val();
        var data = GetAbnormalSum(app.user.id, ddd);
        console.log("【异常汇总】:" + data);
        $("#YCWH").text(data);
    }
    //完成情况汇总
    function WCQK() {
        var ddd = $('#SamedayTime').val();
		
        var data = GetCompletedMaintain(app.user.id, ddd);
        console.log("【完成情况汇总:维护】:" + data);
        $("#WCQK").text(data);
		
		var data_AZ = GetInstallStatement(ddd);
		console.log("【安装结单情况汇总:安装】:" + data_AZ);
		$("#AZJD").text(data_AZ);
    }

    //----------维护任务点击事件-------------
    //立即
    function BtnLIJI() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("立即点击事件" + unixTimestamp);

        var value = "立即";

        //带参数转跳
        app.mainView.router.navigate({
            name: 'personalist',
            params: {
                Maintainlevel: value,
                Sameday: unixTimestamp
            },
        });
    }
    ////当天
    //function BtnDANGTIAN() {
    //    var ddd = $('#SamedayTime').val();

    //    //将日期转换为时间戳
    //    var unixTimestamp = Date.parse(new Date(ddd));
    //    unixTimestamp = unixTimestamp / 1000;
    //    console.log("当天点击事件" + unixTimestamp);

    //    var value = "当天";

    //    //带参数转跳
    //    app.mainView.router.navigate({
    //        name: 'personalist',
    //        params: {
    //            Maintainlevel: value,
    //            Sameday: unixTimestamp
    //        },
    //    });
    //}
    //常规
    function BtnCHANGGUI() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("常规点击事件" + unixTimestamp);

        var value = "常规";

        //带参数转跳
        app.mainView.router.navigate({
            name: 'personalist',
            params: {
                Maintainlevel: value,
                Sameday: unixTimestamp
            },
        });
    }

    //历史未维护
    function unFinishedMaintain() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        var value = "历史未维护";
        //带参数转跳
        app.mainView.router.navigate({
            name: 'personalist',
            params: {
                Maintainlevel: value,
                Sameday: unixTimestamp
            },
        });
    }

    //----------异常汇总点击事件-------------
    function BtnYICHANGWEIHU() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("异常维护点击事件" + unixTimestamp);
        var value = "异常维护";

        //带参数转跳
        app.mainView.router.navigate({
            //name: 'AbnormalSumList',
            name: 'personalist',
            params: {
                Maintainlevel: value,
                Sameday: unixTimestamp
            },
        });
    }

    //----------完成情况点击事件-------------
	//完成情况-维护
    function BtnWANCHENGQINGKWEIHU() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("完成维护点击事件" + unixTimestamp);

        //带参数转跳
        app.mainView.router.navigate({
            name: 'MaintainCompletionStatus',
            params: {
                Sameday: unixTimestamp
            },
        });
    }
	
	//完成情况-结单
	function BtnANZHUANGJIEDAN(){
		var ddd = $('#SamedayTime').val();
		
		//将日期转换为时间戳
		var unixTimestamp = Date.parse(new Date(ddd));
		unixTimestamp = unixTimestamp / 1000;
		console.log("安装单结单点击事件" + unixTimestamp);
		
		//带参数转跳
		app.mainView.router.navigate({
		    name: 'InstallStatement',
		    params: {
		        Sameday: unixTimestamp
		    },
		});
    }

    //----------点击组员事件-------------
    function GetZYRENWU() {
        var ddd = $('#SamedayTime').val();
        var JFName = $("#JFName").text();
        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("进入" + JFName + "组员事件" + unixTimestamp);
        //带参数转跳
        app.mainView.router.navigate({
            name: 'TeamMemberTask',
            params: {
                Sameday: unixTimestamp,
                JFName: JFName
            },
        });
    }

    //----------安装任务点击事件-------------
    //安装任务-立即
    function GetInstallList() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("安装任务[立即]点击事件" + unixTimestamp);

        var value = "立即";

        //带参数转跳
        app.mainView.router.navigate({
            name: 'InstallList',
            params: {
                Installlevel: value,
                Sameday: unixTimestamp
            },
        });
    }
    //安装任务-常规
    function GetInstallList_CG() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("安装任务[常规]点击事件" + unixTimestamp);

        var value = "常规";

        //带参数转跳
        app.mainView.router.navigate({
            name: 'InstallList',
            params: {
                Installlevel: value,
                Sameday: unixTimestamp
            },
        });
    }

    //安装任务-常规
    function GetInstallList_unFinished() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        var value = "历史未安装";
        //带参数转跳
        app.mainView.router.navigate({
            name: 'InstallList',
            params: {
                Installlevel: value,
                Sameday: unixTimestamp
            },
        });
    }

    //----------安装异常汇总点击事件-------------
    function BtnInstallAbnormal() {
        var ddd = $('#SamedayTime').val();

        //将日期转换为时间戳
        var unixTimestamp = Date.parse(new Date(ddd));
        unixTimestamp = unixTimestamp / 1000;
        console.log("安装异常汇总点击事件" + unixTimestamp);

        var value = "安装异常";

        //带参数转跳
        app.mainView.router.navigate({
            name: 'InstallList',
            params: {
                Installlevel: value,
                Sameday: unixTimestamp
            },
        });
    }

    //将数据返回
    return {
        init: init
    };
});