define(["app", "js/TaskAllocation/TaskAllocationView"], function (app, TaskAllocationView) {

    
	
    //定义点击
    var bindings = [
    ];

    //初始化
    function init(query) {
        console.log("_____________________________任务分配模块-首页____________________________________");
        var GetMaintainZFDta = GetMaintainZF(app.user.id);//判断是否是技服组长
		var GetTaskAllocation_ = GetTaskAllocation();
        //console.log(GetTaskAllocation);
        TaskAllocationView.render({
            type: GetMaintainZFDta,
			JFAreaList:JSON.parse(GetTaskAllocation_),
        });
    }

	var jfArea = "";//当前登录用户的负责区域
	var realName = "";//当前用户姓名
	var postName ="";//岗位
    //获得当前登录用户，判断是否是技服组长
    function GetMaintainZF(UserID) {
        var type = ""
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
                if (data_.realName == "超级管理员" || data_.postName == "技服管理员" || data_.postName == "技服组长") {
                    console.log("是技服");
                    type = "1";
                } else {
                    //当前用户不为技服时
                    app.f7.dialog.alert("当前用户不为【技服组长】或【技服管理员】");//提示框
                    type = null;
                }
                jfArea = data_.jfArea;
				realName = data_.realName;
				postName = data_.postName;
            }
        });
		
        return type;
    }

	//查询所属技服组长的区域维护信息
    function GetTaskAllocation() {
		var JFQY = ""
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetTaskAllocation?jfArea=' + jfArea+"&realName="+realName+"&postName="+postName;//;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("区域信息:" +JSON.parse(data));
               JFQY = data;
            }
        });

	return JFQY;
    }


    //将初始化返回
    return {
        init: init
    };
});