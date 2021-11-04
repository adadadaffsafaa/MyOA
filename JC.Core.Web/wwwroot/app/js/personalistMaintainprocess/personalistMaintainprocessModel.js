define(['app'], function (app) {

    //定义model，类似于Entity实体
    function MaintainData(values) {
        values = values || {};
		this.id = values['id'] || app.utils.generateGUID();

		this.CarNum = values['CarNum'] || '';//车牌
		this.CarNumber = values['CarNumber'] || '';//自编号
		this.troubleMess = values['troubleMess'] || '';//故障描述
		this.TechnicalProposal = values['TechnicalProposal'] || '';//技术建议
		this.ProcessMess = values['ProcessMess'] || '';//处理情况
		this.ShareMess = values['ShareMess'] || '';//维护心得
		this.CommunicateExperience = values['CommunicateExperience'] || '';//沟通心得
		this.YNArtificialDestruction = values['YNArtificialDestruction'] || '';//是否人为破坏
		this.YNReplacementParts = values['YNReplacementParts'] || '';//是否更换配件
		this.GPSAddress = values['GPSAddress'] || '';//定位地址
		
		
		this.userId = values['userId'] || '';//用户id
		
    }

    return MaintainData;
});