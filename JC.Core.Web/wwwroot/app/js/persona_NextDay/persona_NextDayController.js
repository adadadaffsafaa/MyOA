define(["app", "js/persona_NextDay/persona_NextDayView", "js/contacts/contactModel"], function (app, persona_NextDayView) {

    //定义点击
    var bindings = [{
        element: '.item-link_TheNextDay',
        event: 'click',
        handler: GetMaintainTask
    },
    ];

    //设置DOm7
    var $$ = Dom7;
    var Sameday = '次日任务';

    //初始化
    function init(query) {
        console.log("次日");
        var jsonvalue = GetMaintainTask(Sameday);
        var GetMaintainZFDta = GetMaintainZF(app.user.id);
        var GetGetAbnormalSum = GetAbnormalSum(app.user.id, Sameday);
		var GetCompletedMaintain_ = GetCompletedMaintain(app.user.id,Sameday);
        persona_NextDayView.render({
            jsonvalue: jsonvalue,
            bindings: bindings,//调用点击事件
            Sameday: Sameday,
            list: GetMaintainZFDta,
            userId: app.userId,
            AbnormalSum: GetGetAbnormalSum,
			CompletedMaintain:GetCompletedMaintain_,
        });
        //GetMaintainTask();
    }

    //获取维护任务事件
    function GetMaintainTask(Sameday) {
        //console.log("获取维护任务");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintainTask?Sameday=' + Sameday + "&UserID=" + app.user.id;//定义接口Ip
        console.log("接口API:" + ajaxUrl);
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

    //获取当前【登录用户】的【次日】【异常】维护单
    function GetAbnormalSum(userId, Sameday) {
        console.log("异常汇总方法" + userId + "|" + Sameday);
        var GetValue = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/AbnormalSum?Sameday=' + Sameday + "&UserID=" + app.user.id;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("异常汇总数量:" + data);
                GetValue = data;
            }
        });
        return GetValue;
    }

	//获取当前【登录用户】的【当天】【已完成】维护单
	function GetCompletedMaintain(userId,Sameday){
		console.log("已完成情况"+userId+"|"+Sameday);
		var GetValue = "";
		var ajaxUrl = app.postUrl + 'AppMaintainData/CompletedMaintainSum?Sameday=' + Sameday + "&UserID=" + app.user.id;
		app.f7.request({
		    url: ajaxUrl,
		    method: "Post",
		    async: false,//必须要同步，而不是异步
		    success: function (data, status, xhr) {
		        console.log("已完成总数量:" + data);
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


    //将数据返回
    return {
        init: init
    };
});