define(["app", "js/TeamMemberTask/TeamMemberTaskView", "jquery"], function (app, TeamMemberTaskView, $) {

    //定义点击
    var bindings = [{
        element: '.item-link-LIJI',
        event: 'click',
        handler: BtnLIJI
    },
	{
	    element: '.item-link-DANGTIAN',
	    event: 'click',
	    handler: BtnDANGTIAN
	},
	{
	    element: '.item-link-CHANGGUI',
	    event: 'click',
	    handler: BtnCHANGGUI
	},
    ];

    //设置DOm7
    var $$ = Dom7;
	var GetTime="";
	var GetJFName="";
    //初始化
    function init(query) {
        console.log("_____________________________组员任务初始化____________________________________");
		console.log(query.JFName);
		//console.log("维护日期:"+query.TitleTime);
		console.log("维护时间戳:"+query.Sameday);
		
		GetTime = query.Sameday;
		GetJFName = query.JFName;
		$("#JFName").text(query.JFName+"维护任务");

		var jsonvalue = GetTeamMemberTask(query.Sameday,query.JFName);

        TeamMemberTaskView.render({
			jsonvalue: jsonvalue,
			JFName:query.JFName,
			Sameday:query.Sameday,
            bindings: bindings,//调用点击事件
        });
    }

    //获取维护任务事件
    function GetTeamMemberTask(Sameday,JFName) {
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetTeamMemberTask?Sameday=' + Sameday+"&JFName="+JFName;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log(data);
                GetValue = data;
            }
        });
        return GetValue;
    }
	
	//----------组员维护任务点击事件-------------
   //立即
   function BtnLIJI() {
		console.log("组员立即点击事件" + GetTime);
       var value = "立即";
   
       //带参数转跳
       app.mainView.router.navigate({
           name: 'TeamMemberTaskList',
           params: {
               Maintainlevel: value,
               Sameday: GetTime,
			   JFName:GetJFName
           },
       });
   }
   
   //当天
   function BtnDANGTIAN() {
	   console.log("组员当天当天点击事件" + GetTime);
       var value = "当天";
   
       //带参数转跳
       app.mainView.router.navigate({
           name: 'TeamMemberTaskList',
           params: {
               Maintainlevel: value,
               Sameday: GetTime,
			   JFName:GetJFName
           },
       });
   }
   
   //常规
   function BtnCHANGGUI() {

       console.log("组员常规点击事件" + GetTime);
   
       var value = "常规";
   
       //带参数转跳
       app.mainView.router.navigate({
           name: 'TeamMemberTaskList',
           params: {
               Maintainlevel: value,
               Sameday: GetTime,
			   JFName:GetJFName
           },
       });
   }
   
    //将数据返回
    return {
        init: init
    };
});