define(['hbs!js/InstallAbnormalRegistration/InstallAbnormalRegistration'], function (Template) {
    var $ = Dom7;


    function render(params) {
		console.log("__________________________________________");
        console.log("进入异常车辆记录页面渲染....");
		console.log("车牌号:"+params.CarInfo.carNum);
		console.log("客户异常情况:"+params.HKAbnormalSituation);
		console.log("自己内部异常情况:"+params.NBAbnormalSituation);
		
        //将返回的容器html放在事件中
		$('.page-content-Ab').html(Template({ CKSimInfoID: params.CarInfo.id, carNum: params.CarInfo.carNum, AbnormalType: params.CarInfo.abnormalType,HKAbnormalSituationData:params.HKAbnormalSituation,NBAbnormalSituationData:params.NBAbnormalSituation}));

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