define(["app", "js/personalist/personalistView","jquery"], function (app, personalistView, $) {

    //定义点击按钮
    var bindings = [{
        element: '.contact-add-link',
        event: 'click',
        handler: GetMaintenanceSheet
    }
    ];

    //设置DOm7
    var $$ = Dom7;

    //初始化
    function init(query) {
        //console.log("维护单初始化");
        console.log("控制器接收传值维护等级:" + query.Maintainlevel);
		console.log("控制器接收传值当前时间:" + query.Sameday);
		console.log("当前登录用户id:" + app.user.id);
        //调用事件
        var Personas;
        if (query.Area != "" && query.Area != null && query.Sameday != "" && query.Sameday != null) {
            Personas = GetMaintenanceSheet(query.Area, query.Sameday);//绑定model实体
            query.Maintainlevel = query.Area;
        } else {
            Personas = GetMaintenanceSheet(query.Maintainlevel, query.Sameday);//绑定model实体
        }
        //console.log(Personas);

        personalistView.render({
            model: JSON.parse(Personas),//转成json格式
			Maintainlevel:query.Maintainlevel,//维护级别
			Sameday:query.Sameday,//当天任务
			UserID:app.user.id,//当前登录用户id
            bindings: bindings,//调用点击事件
        });

    }

    //获取维护任务列表事件
    function GetMaintenanceSheet(Maintainlevel,Sameday) {
        //console.log("进入-获取单任务");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintainTask_GroupByXJuser?Maintainlevel=' + Maintainlevel+"&Sameday="+Sameday+"&UserID="+app.user.id;
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("测试返回值:" + data);
                GetValue = data;
            }
        });
        //console.log("得到-获取单值:" + GetValue);
        return GetValue;
    }

	
	//点击返回时间
	//$(".link-back").click(function(){
	  //app.mainView.router.back();//简单的返回上一个页面，不需要参数
	//});


    //将数据返回
    return {
        init: init
    };
});