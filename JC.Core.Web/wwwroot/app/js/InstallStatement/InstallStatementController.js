define(["app", "js/InstallStatement/InstallStatementView", "jquery"], function (app, InstallStatementView, $) {

    //定义点击按钮
    var bindings = [
        //左上角返回任务首页按钮
        {
            element: '.back_GoToHome',
            event: 'click',
            handler: BackToHome
        },
    ];

    //设置DOm7
    var $$ = Dom7;

    //初始化
    function init(query) {
        //接收传值
        console.log("已结单的安装单初始化");
        console.log("当前登录用户id:" + app.user.id);
        console.log("【已结单】的安装时间:" + query.Sameday);

        //调用事件
        var InstallStatemenList = GetInstallStatementList(query.Sameday);//绑定model实体

        InstallStatementView.render({
            model: JSON.parse(InstallStatemenList),//转成json格式
            Sameday: query.Sameday,//当天任务
            UserID: app.user.id,//当前登录用户id
            bindings: bindings,//调用点击事件
        });

    }

    //获取已结单列表事件
    function GetInstallStatementList(Sameday) {
        console.log("进入-获取已结单的安装单");
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'APPInstall/GetInstallStatementList?Sameday=' + Sameday + "&UserID=" + app.user.id;
        //F7跨域调用接口写法
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("安装【结单】列表返回数据:" + data);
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