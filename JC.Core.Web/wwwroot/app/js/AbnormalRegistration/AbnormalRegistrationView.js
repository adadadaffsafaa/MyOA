define(['hbs!js/AbnormalRegistration/AbnormalRegistration'], function (Template) {
    var $ = Dom7;


    function render(params) {
		console.log("__________________________________________");
        console.log("进入异常车辆记录页面渲染....");
		console.log("车牌号:"+params.CarAndType.carNum);
		console.log("故障类型:"+params.CarAndType.abnormalType);
		console.log("客户异常情况:"+params.HKAbnormalSituation);
		console.log("自己内部异常情况:"+params.NBAbnormalSituation);
		
        //将返回的容器html放在事件中
        $('.page-content-Ab').html(Template({MaintainDataID:params.CarAndType.id,carNum:params.CarAndType.carNum,AbnormalType:params.CarAndType.abnormalType,HKAbnormalSituationData:params.HKAbnormalSituation,NBAbnormalSituationData:params.NBAbnormalSituation}));

		bindEvents(params.bindings);
		
    }
	
	function bindEvents(bindings) {
		console.log("进入异常记录点击view");
		for (var i in bindings) {
			$(bindings[i].element).on(bindings[i].event, bindings[i].handler);
			console.log("点击按钮的类名:"+bindings[i].element);
		}
	}

    return {
        render: render
    };
});