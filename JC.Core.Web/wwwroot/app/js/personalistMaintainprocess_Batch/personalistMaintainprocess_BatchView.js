define(['hbs!js/personalistMaintainprocess_Batch/personalistMaintainprocess_Batch'], function (Template) {
    var $ = Dom7;


    function render(params) {
		console.log("__________________________________________");
        console.log("进入批量维护单处理页面渲染....");
		console.log("完整params对象:", params);
		console.log("选中的车辆数据:", params.selectedCars);
		console.log("selectedCars类型:", typeof params.selectedCars);
		console.log("selectedCars是否为数组:", Array.isArray(params.selectedCars));
		console.log("selectedCars长度:", params.selectedCars ? params.selectedCars.length : 0);
		console.log("当前登录用户id:"+params.userId);
		
		if (params.selectedCars && params.selectedCars.length > 0) {
			console.log("第一辆车的数据:", params.selectedCars[0]);
		}
		
        //将返回的容器html放在事件中
        var html = Template({
            selectedCars: params.selectedCars || [],
            selectedIds: params.selectedIds || '',
            userId: params.userId || '',
            GetPartsInfoList: params.GetPartsInfoList || [],
            GetSBTypeList: params.GetSBTypeList || []
        });
        
        console.log("生成的HTML长度:", html.length);
        $('.personalistMaintainprocess_Batch_Edit').html(html);

		bindEvents(params.bindings);
		
    }
	
	function bindEvents(bindings) {
		console.log("进入点击view");
		for (var i in bindings) {
			$(bindings[i].element).on(bindings[i].event, bindings[i].handler);
			console.log("点击按钮的类名:"+bindings[i].element);
		}
	}

    return {
        render: render
    };
});
