define(['hbs!js/persona/persona'], function (Template) {
    var $ = Dom7;
    var Now = 0;
    var SameDay = 0;
    var Routine = 0;
	var showbyarea;
	//初次加载渲染
    function render(params) {
        console.log("__________________________________________");
        console.log("进入当天任务页面渲染....");
        //console.log("当天维护任务数量:" + params.jsonvalue);
        //console.log("显示的成员:" + JSON.parse(params.list));

        var DDR;
		var biaoshi;//用于前端页面进行【关联人员显示】判断标识
        if (JSON.parse(params.list) != '当前用户无关联人员！') {
            DDR = JSON.parse(params.list);
			biaoshi = 0;
		}
		
        if (JSON.parse(params.list) == '当前用户无关联人员！') {

            DDR = JSON.parse(params.list);
			biaoshi = 1;
			
		}
        if (params.changeModel == "分类模式") {
            showbyarea = params.changeModel;
		} else {
			showbyarea = null;
		}

        if (params.installAreaSum != "" && params.installAreaSum != null) {
            typeI = params.installAreaSum;
        } else {
            typeI = null;
        }
        if (params.maintainAreaSum != "" && params.maintainAreaSum != null) {
            typeM = params.maintainAreaSum;
        } else {
            typeM = null;
        }
		
		//安装任务数量
		var AZLIJI = "";
		var AZCG = "";
		var unFinishedInstall = "";
		var a = params.InstallLIJISum.replace("\"", "").replace("\"", "");//去掉双引号
		var strs = new Array(); //定义一数组 
		strs = a.split(","); //字符分割 
		for (i = 0; i < a.length; i++) {
		    AZLIJI = strs[0];
			AZCG = strs[1];
			unFinishedInstall = strs[2];
		}
		
		//维护任务数量
        var c1 = "";
        //var c2 = "";
		var c3 = "";
		var unFinishedMaintain = "";
        var a = params.jsonvalue.replace("\"", "").replace("\"", "");//去掉双引号
        var strs = new Array(); //定义一数组 
        strs = a.split(","); //字符分割 
        for (i = 0; i < a.length; i++) {
            c1 = strs[0];
            //c2 = strs[1];
			c3 = strs[1];
			unFinishedMaintain = strs[2];
            
        }
        console.log("当前时间为:" + params.time+"="+params.shijianchuo);
        //console.log("当前登录用户id:"+params.userId);
        //将返回的容器html放在事件中
        $('.persona').html(Template({ changeModel: params.changeModel,typeI: typeI, typeM: typeM, installAreaSum: params.installAreaSum,maintainAreaSum: params.maintainAreaSum, AZLIJI: AZLIJI, AZCG: AZCG, unFinishedInstall: unFinishedInstall, InstallStatement: params.InstallStatement, c1: c1, c3: c3, unFinishedMaintain: unFinishedMaintain, Sameday: params.Sameday, List: DDR, biaoshi: biaoshi, showbyarea: showbyarea, userId: params.userId, InstallAbnormalSum: params.InstallAbnormalSum,AbnormalSum:params.AbnormalSum,CompletedMaintain:params.CompletedMaintain,time:params.time,shijianchuo:params.shijianchuo}));

        bindEvents(params.bindings);
    }
	
	//追加渲染组员
    function renderList(params) {
        console.log("清空");
        $("#ZYList").empty();
        console.log("选择后的日期:" + params.time);
        console.log("选择后的时间戳:" + params.shijianchuo);

        if (params.changeModel == "分类模式") {
            showbyarea = params.changeModel;
        } else {
            showbyarea = null;
        }
        if (params.installAreaSum != "" && params.installAreaSum != null) {
            typeI = params.installAreaSum;
        } else {
            typeI = null;
        }
        if (params.maintainAreaSum != "" && params.maintainAreaSum != null) {
            typeM = params.maintainAreaSum;
        } else {
            typeM = null;
        }

        //安装任务数量
		var AZLIJI2 = "";
		var AZCG2 = "";
		var unFinishedInstall = "";
		var a2 = params.InstallLIJISum.replace("\"", "").replace("\"", "");//去掉双引号
		var strs2 = new Array(); //定义一数组 
		strs2 = a2.split(","); //字符分割 
		for (i = 0; i < a2.length; i++) {
		    AZLIJI2 = strs2[0];
			AZCG2 = strs2[1];
			unFinishedInstall = strs2[2];
		}
		
		//维护任务数量
        var c1 = "";
        //var c2 = "";
		var c3 = "";
		var unFinishedMaintain = "";
        var a = params.jsonvalue.replace("\"", "").replace("\"", "");//去掉双引号
        var strs = new Array(); //定义一数组 
        strs = a.split(","); //字符分割 
        for (i = 0; i < a.length; i++) {
            c1 = strs[0];
            //c2 = strs[1];
			c3 = strs[1];
			unFinishedMaintain = strs[2];
            
        }

        var DDR;
        var biaoshi;//用于前端页面进行【关联人员显示】判断标识
        if (JSON.parse(params.list) != '当前用户无关联人员！') {
            DDR = JSON.parse(params.list);
            biaoshi = 0;
            for (var i = 0; i < DDR.length; i++) {
                var industry = DDR[i];
                console.log(industry);
                $("#ZYList").append("<a href='/TeamMemberTask/Sameday/" + params.shijianchuo + "/JFName/" + industry + "/' class='item-link-ZYRENWU item-content' <div class='item-media imgb'> <img src='https://cdn.framework7.io/placeholder/fashion-88x88-4.jpg' width='30'> </div> <div class='item-inner'> <div class='item-title-row> <div class='item-title-Btn'>" + industry + "</div> </div> </div> </a>");
            }
        }
        if (JSON.parse(params.list) == '当前用户无关联人员！') {

            DDR = JSON.parse(params.list);
            biaoshi = 1;
            for (var i = 0; i < DDR.length; i++) {
                var industry = DDR[i];
                console.log(industry);
                $("#ZYList").append("<a class='item-link-ZYRENWU item-content' <div class='item-media imgb'> </div> <div class='item-inner'> <div class='item-title-row> <div class='item-title-Btn'>" + industry + "</div> </div> </div> </a>");
            }
        }

        $('.persona').html(Template({ changeModel: params.changeModel, typeI: typeI, typeM: typeM, installAreaSum: params.installAreaSum, maintainAreaSum: params.maintainAreaSum, AZLIJI: AZLIJI2, AZCG: AZCG2, unFinishedInstall: unFinishedInstall, InstallStatement: params.InstallStatement, c1: c1, c3: c3, unFinishedMaintain: unFinishedMaintain, Sameday: params.Sameday, List: DDR, biaoshi: biaoshi, showbyarea: showbyarea, userId: params.userId, InstallAbnormalSum: params.InstallAbnormalSum, AbnormalSum: params.AbnormalSum, CompletedMaintain: params.CompletedMaintain, time: params.time, shijianchuo: params.shijianchuo }));

        bindEvents(params.bindings);
    }

    function bindEvents(bindings) {
        for (var i in bindings) {
            $(bindings[i].element).on(bindings[i].event, bindings[i].handler);
            //console.log("点击按钮的类名:" + bindings[i].element);
        }
    }

    return {
        render: render,
		renderList:renderList
    };
});