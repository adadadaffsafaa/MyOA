define(["app", "js/InstallList/InstallListView", "jquery"], function (app, InstallListView, $) {

    //设置DOm7
    var $$ = Dom7;

    //定义点击按钮
    var bindings = [
        //左上角返回任务首页按钮
        {
            element: '.back_GoToHome',
            event: 'click',
            handler: BackToHome
        },
    ];

    //初始化
    function init(query) {
        //console.log("维护单初始化");
        console.log("安装任务收传值安装等级:" + query.Installlevel);
        console.log("安装任务收传值当前时间:" + query.Sameday);
        console.log("当前登录用户id:" + app.user.id);
        //调用事件
        var InstallList;//绑定model实体
        if (query.Area != "" && query.Area != null && query.Sameday != "" && query.Sameday != null) {
            InstallList = GetInstallList(query.Area, query.Sameday);//绑定model实体
        } else {
            InstallList = GetInstallList(query.Installlevel, query.Sameday);//绑定model实体
        }

        var data = eval(InstallList);

        //console.log(Personas);

        InstallListView.render({
            model: JSON.parse(InstallList),//转成json格式
            Maintainlevel: query.Maintainlevel,//安装级别
            Sameday: query.Sameday,//当天任务
            UserID: app.user.id,//当前登录用户id
            bindings: bindings,//调用点击事件
        });

        var i = 0;
        do {
            if (data[i].customerPayment == "技服代收" && data[i].collectingAmount > 0) {
                $(".collectingAmount").css('display', '');
            }
            if (data[i].isTakeProve == "是") {
                $(".isTakeProve").css('display', '');
            }
            if (data[i].isTakeContract == "是") {
                $(".isTakeContract").css('display', '');
            }
            if (data[i].isNeedTurnTheNet == "是") {
                $(".isNeedTurnTheNet").css('display', '');
            }
            if (data[i].isCollectFreightInfo == "是") {
                $(".isCollectFreightInfo").css('display', '');
            }
            i++;
        } while (i < data.length);
        

    }

    //获取安装任务列表事件
    function GetInstallList(Installlevel, Sameday) {
        //console.log("进入-获取单任务");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallList?Installlevel=' + Installlevel + "&Sameday=" + Sameday + "&UserID=" + app.user.id;
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("安装列表返回数据:" + data);
                GetValue = data;
            }
        });
        return GetValue;
    }

    //左上角返回按钮（自定义按钮）:返回【任务首页Home】
    function BackToHome() {
        console.log("点击返回任务首页");

        //无参数返回转跳
        app.mainView.router.navigate({
            name: 'persona'
        });
    }

    //将数据返回
    return {
        init: init
    };
});